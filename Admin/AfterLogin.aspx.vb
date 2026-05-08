
Partial Class Admin_AfterLogin
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            If Session("UserAdmin") IsNot Nothing Then
            Else
                Response.Redirect("index.html")
            End If
        End If
    End Sub
End Class
