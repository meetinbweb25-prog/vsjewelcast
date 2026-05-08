
Partial Class test
    Inherits System.Web.UI.Page
    Dim cls As New clsConnection
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim toadd() As String = {"romy1388@gmail.com"}
        Dim s As String = cls.SendMail("test", "display string", toadd, "test")
        Response.Write(s)
    End Sub
End Class
