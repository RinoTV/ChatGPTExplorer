Option Strict On
Option Explicit On

Imports System
Imports System.Collections.Generic

Namespace Core.Models

    Public Class Message

        Public Property Id As String

        Public Property Role As MessageRole

        Public Property Content As String

        Public Property CreatedAt As DateTime?

        Public Property Assets As List(Of Asset)

        Public Sub New()
            Assets = New List(Of Asset)()
        End Sub

    End Class

End Namespace
