Option Strict On
Option Explicit On

Imports System

Namespace Core.Models

    Public Class Asset

        Public Property Id As String
        Public Property FileName As String
        Public Property OriginalFileName As String
        Public Property FullPath As String

        Public Property SizeBytes As Long
        Public Property Sha256 As String

        Public Property Type As AssetType

        Public Property MimeType As String

        Public Property CreatedAt As DateTime?

        Public Property ConversationId As String

        Public Property MessageId As String

        Public Property IsRecovered As Boolean

    End Class

End Namespace
