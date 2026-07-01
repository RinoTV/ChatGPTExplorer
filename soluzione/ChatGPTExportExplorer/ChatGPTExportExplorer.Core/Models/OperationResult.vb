Option Strict On
Option Explicit On

Namespace Core.Models

    Public Class OperationResult

        Public Property Success As Boolean
        Public Property Message As String
        Public Property Exception As Exception

        Public Shared Function Ok(Optional msg As String = "") As OperationResult
            Return New OperationResult With {
                .Success = True,
                .Message = msg
            }
        End Function

        Public Shared Function Fail(msg As String, Optional ex As Exception = Nothing) As OperationResult
            Return New OperationResult With {
                .Success = False,
                .Message = msg,
                .Exception = ex
            }
        End Function

    End Class

End Namespace
