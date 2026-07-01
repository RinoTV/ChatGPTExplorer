Option Strict On
Option Explicit On

Imports ChatGPTExportExplorer.Core.Core.Database
Imports ChatGPTExportExplorer.Core.Core.Models
Imports Microsoft.Data.Sqlite

Namespace Core.Services

    Public Class SearchIndexer

        Private ReadOnly _db As DatabaseManager

        Public Sub New(db As DatabaseManager)
            _db = db
        End Sub

        Public Sub Index(conversations As List(Of Conversation))

            Using conn As New SqliteConnection(_db.ConnectionString)
                conn.Open()

                For Each conv In conversations

                    For Each msg In conv.Messages

                        ' =========================
                        ' MESSAGES
                        ' =========================
                        Dim cmd = conn.CreateCommand()

                        cmd.CommandText =
"
INSERT OR REPLACE INTO Messages
(Id, ConversationId, Role, Content, CreatedAt)
VALUES ($id, $cid, $role, $content, $created);
"

                        cmd.Parameters.AddWithValue("$id", msg.Id)
                        cmd.Parameters.AddWithValue("$cid", conv.Id)
                        cmd.Parameters.AddWithValue("$role", msg.Role.ToString())
                        cmd.Parameters.AddWithValue("$content", msg.Content)
                        cmd.Parameters.AddWithValue("$created", If(msg.CreatedAt.HasValue, msg.CreatedAt.Value.ToString("O"), ""))

                        cmd.ExecuteNonQuery()

                        ' =========================
                        ' FTS INDEX
                        ' =========================
                        Dim fts = conn.CreateCommand()

                        fts.CommandText =
"
INSERT INTO MessagesFTS(Content, MessageId, ConversationId)
VALUES ($content, $mid, $cid);
"

                        fts.Parameters.AddWithValue("$content", msg.Content)
                        fts.Parameters.AddWithValue("$mid", msg.Id)
                        fts.Parameters.AddWithValue("$cid", conv.Id)

                        fts.ExecuteNonQuery()

                    Next

                Next

            End Using

        End Sub

    End Class

End Namespace