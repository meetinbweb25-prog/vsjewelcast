Imports Microsoft.VisualBasic
Imports System.Collections.Generic
Imports System.Web

Public NotInheritable Class Util
    Private Sub New()
    End Sub
    Public Shared Sub DisplayMessage(ByVal message As String)
        If TryCast(HttpContext.Current.Session("Messages"), List(Of String)) Is Nothing Then
            HttpContext.Current.Session("Messages") = New List(Of String)()
        End If
        TryCast(HttpContext.Current.Session("Messages"), List(Of String)).Add(message)
    End Sub
End Class

