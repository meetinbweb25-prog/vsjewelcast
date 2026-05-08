Imports System.Data.SqlClient
Imports System
Imports System.Data
Partial Class Admin_ChangePassword
    Inherits System.Web.UI.Page
    Dim ObjConn As New clsConnection
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Page.SetFocus(txtOldPassword)
        txtOldPassword.Focus()
    End Sub

    Protected Sub btn_confirm_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_confirm.Click
        Dim intChk As New Int64
        intChk = ObjConn.ReturnScaler("Login_CheckUserLogin", _
                                    New SqlParameter("@UserName", Session("UserAdmin")), _
                                    New SqlParameter("@Pwd", ObjConn.ReplaceQuotes(txtOldPassword.Text, 0)))
        If intChk <= 0 Then

            lblError.Text = "Please type valid Old Password"
            Page.SetFocus(txtOldPassword)
        Else
            ObjConn.ExecuteDA("Update_AdminPassword", _
                                  New SqlParameter("@UserName", Session("UserAdmin").ToString()), _
                                New SqlParameter("@Password", ObjConn.ReplaceQuotes(txtNewPassword.Text, 0)))


            lblError.Text = "Password has been changed Successfully."
            txtNewPassword.Text = ""
            txtOldPassword.Text = ""
            txtConfirmPassword.Text = ""
        End If
    End Sub
    Protected Sub btn_reset_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_reset.Click
        txtNewPassword.Text = ""
        txtOldPassword.Text = ""
        txtConfirmPassword.Text = ""
        lblError.Text = ""
    End Sub

End Class
