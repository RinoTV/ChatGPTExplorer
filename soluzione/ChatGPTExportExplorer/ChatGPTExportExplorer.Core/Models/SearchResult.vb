Option Strict On
Option Explicit On

Namespace Core.Models

    Public Class SearchResult

        Public Property ConversationId As String
        Public Property MessageId As String

        Public Property Snippet As String

        Public Property Score As Double

    End Class

End Namespace