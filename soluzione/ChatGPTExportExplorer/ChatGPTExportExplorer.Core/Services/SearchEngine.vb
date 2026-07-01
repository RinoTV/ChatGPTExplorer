Option Strict On
Option Explicit On

Imports ChatGPTExportExplorer.Core.Core.Database
Imports ChatGPTExportExplorer.Core.Core.Models
Imports Microsoft.Data.Sqlite

Namespace Core.Services

    Public Class SearchEngine

        Private ReadOnly _db As DatabaseManager

        Public Sub New(db As DatabaseManager)
            _db = db
        End Sub

        Public Function Search(query As String) As List(Of SearchResult)

            Dim results As New List(Of SearchResult)

            Using conn As New SqliteConnection(_db.ConnectionString)
                conn.Open()

                Dim cmd = conn.CreateCommand()

                cmd.CommandText =
"
SELECT MessageId, ConversationId, Content
FROM MessagesFTS
WHERE MessagesFTS MATCH $q
LIMIT 100;
"

                cmd.Parameters.AddWithValue("$q", query)

                Using reader = cmd.ExecuteReader()

                    While reader.Read()

                        results.Add(New SearchResult With {
                            .MessageId = reader.GetString(0),
                            .ConversationId = reader.GetString(1),
                            .Snippet = reader.GetString(2),
                            .Score = 1.0
                        })

                    End While

                End Using

            End Using

            Return results

        End Function

    End Class

End Namespace
