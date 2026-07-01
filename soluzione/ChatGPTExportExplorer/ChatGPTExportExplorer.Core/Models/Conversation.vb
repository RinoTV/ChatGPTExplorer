Option Strict On
Option Explicit On

Imports System
Imports System.Collections.Generic

Namespace Core.Models

    Public Class Conversation

        Public Property Id As String

        Public Property Title As String

        Public Property CreatedAt As DateTime?

        Public Property UpdatedAt As DateTime?

        Public Property Messages As List(Of Message)

        Public Sub New()
            Messages = New List(Of Message)()
        End Sub

    End Class

End Namespace
