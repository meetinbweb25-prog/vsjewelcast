Imports System.Data
Imports System.Data.SqlClient
Imports System.IO

Partial Class Admin_Default
    Inherits System.Web.UI.Page
    Dim clsCon As New clsConnection
    Dim sqlRdr As SqlDataReader
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        lblMsg.Text = ""
        If Not Page.IsPostBack Then
            Session("UserAdmin") = Nothing
            Session("AdminId") = Nothing
            txtUserName.Focus()
        End If
    End Sub
    Private Sub clearall()
        txtUserName.Text = ""
        txtPassword.Text = ""
    End Sub
    Protected Sub btnlogin_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_login.Click
        sqlRdr = clsCon.ReturnDataReader("RetriveData", New SqlParameter("@selectclause", "*"), New SqlParameter("@fromclause", "AdminLogin"), _
        New SqlParameter("@whereclause", "where UserName='" & clsCon.ReplaceQuotes(txtUserName.Text, 0) & "' and password ='" & clsCon.ReplaceQuotes(txtPassword.Text, 0) & "'"))
        If sqlRdr.HasRows Then
            While sqlRdr.Read()
                Session.Add("UserAdmin", sqlRdr("UserName"))
                Session.Add("AdminId", sqlRdr("Id"))
                Response.Redirect("AfterLogin.html")
            End While
        Else
            lblMsg.Text = "Invalid User or Password"
            txtUserName.Focus()
        End If
        clearall()
    End Sub

    Protected Sub btn_reset_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_reset.Click
        clearall()
        txtUserName.Focus()
    End Sub
End Class
