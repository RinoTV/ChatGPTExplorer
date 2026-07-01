Option Strict On
Option Explicit On

Imports Microsoft.Data.Sqlite
Imports System.IO

Namespace Core.Database

    'Public Class DatabaseManager

    '    Private ReadOnly _dbPath As String

    '    Public Sub New(baseFolder As String)

    '        _dbPath = Path.Combine(baseFolder, "export_index.db")

    '        If Not File.Exists(_dbPath) Then
    '            CreateDatabase()
    '        End If

    '    End Sub
    Public Class DatabaseManager

            Private ReadOnly _dbPath As String

            Public Sub New(baseFolder As String)

                _dbPath = Path.Combine(baseFolder, "export_index.db")

                If Not File.Exists(_dbPath) Then
                    CreateDatabase()
                End If

            End Sub

            Public ReadOnly Property ConnectionString As String
                Get
                    Return $"Data Source={_dbPath}"
                End Get
            End Property

            Private Sub CreateDatabase()

                Using conn As New SqliteConnection(ConnectionString)
                    conn.Open()

                    Dim cmd As SqliteCommand = conn.CreateCommand()

                    ' =========================
                    ' CONVERSATIONS
                    ' =========================
                    cmd.CommandText =
    "
CREATE TABLE Conversations (
    Id TEXT PRIMARY KEY,
    Title TEXT,
    CreatedAt TEXT
);
"
                    cmd.ExecuteNonQuery()

                    ' =========================
                    ' MESSAGES
                    ' =========================
                    cmd.CommandText =
    "
CREATE TABLE Messages (
    Id TEXT PRIMARY KEY,
    ConversationId TEXT,
    Role TEXT,
    Content TEXT,
    CreatedAt TEXT
);
"
                    cmd.ExecuteNonQuery()

                    ' =========================
                    ' ASSETS
                    ' =========================
                    cmd.CommandText =
    "
CREATE TABLE Assets (
    Id TEXT PRIMARY KEY,
    MessageId TEXT,
    ConversationId TEXT,
    FileName TEXT,
    OriginalFileName TEXT,
    Path TEXT,
    Type TEXT
);
"
                    cmd.ExecuteNonQuery()

                    ' =========================
                    ' FTS (FULL TEXT SEARCH)
                    ' =========================
                    cmd.CommandText =
    "
CREATE VIRTUAL TABLE MessagesFTS USING fts5(
    Content,
    MessageId,
    ConversationId
);
"
                    cmd.ExecuteNonQuery()

                End Using

            End Sub

        End Class

End Namespace
