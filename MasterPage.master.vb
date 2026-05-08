
Imports System.IO
Imports System.Data
Imports System.Data.SqlClient
Partial Class MasterPage
    Inherits System.Web.UI.MasterPage
    Dim clsCon As New clsConnection
    Dim ds, ds1 As DataSet
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session("user") IsNot Nothing Then
            pnlLogout.Visible = True
            pnlLogin.Visible = False
            GetUserDetail()
        Else
            pnlLogout.Visible = False
            pnlLogin.Visible = True
        End If
        BindNews()
    End Sub
    Protected Sub btnLogin_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLogin.Click

        ds1 = New DataSet()
        ds1.Clear()
        ds1 = clsCon.ReturnDataSet("RetriveData", New SqlParameter("@selectclause", "*"), New SqlParameter("@fromclause", "Member"), _
                     New SqlParameter("@whereclause", "where email='" + clsCon.ReplaceQuotes(txtEmail.Text.Trim(), 0) + "' and password='" + clsCon.ReplaceQuotes(txtPassword.Text.Trim(), 0) + "' and IsActive=1"))

        If ds1.Tables(0).Rows.Count = 0 Then
            lblMsg.Text = "Wrong Credential"
            txtPassword.Focus()
            Exit Sub
        Else
            If (ds1.Tables(0).Rows(0).Item("IsAuthorized")) Then
                Session("user") = ds1.Tables(0).Rows(0).Item("Id").ToString()
                lblUser.Text = ds1.Tables(0).Rows(0).Item("Name").ToString() + " ,"
                txtEmail.Text = ""
                txtPassword.Text = ""
                lblMsg.Text = ""
                pnlLogin.Visible = False
                pnlLogout.Visible = True
            Else
                lblMsg.Text = "Wait For Approval"
                txtPassword.Focus()
                Exit Sub
            End If
        End If
    End Sub
    Protected Sub btnLogout_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLogout.Click
        Session("user") = Nothing
        pnlLogin.Visible = True
        pnlLogout.Visible = False
    End Sub
    Private Sub GetUserDetail()
        Dim ds2 As New DataSet
        Dim str As String
        str = "select * from member where Id='" & Session("user") & "' and IsActive=1 "
        ds2 = clsCon.ReturnDataSet_sql(str)
        If ds2.Tables(0).Rows.Count > 0 Then
            lblUser.Text = ds2.Tables(0).Rows(0).Item("Name").ToString() + " ,"
        End If
    End Sub

    Private Sub BindNews()
        Dim dsnews As New DataSet
        dsnews = clsCon.ReturnDataSet("RetriveData1", New SqlParameter("@selectP", "*,CONVERT(varchar,createdate,106) as cd"), New SqlParameter("TblNm", "Manage_News"), _
                                      New SqlParameter("strWhereClause", "where isdisplay=1 and isactive=1 order by createdate desc"))

        If dsnews.Tables(0).Rows.Count > 0 Then
            rptnews.DataSource = dsnews
            rptnews.DataBind()
        End If
    End Sub

    Protected Sub btnmore_Click(sender As Object, e As EventArgs) Handles btnmore.Click
        Response.Redirect("News.html")
    End Sub

    Protected Sub btnForGotPwd_Click(sender As Object, e As System.EventArgs) Handles btnForGotPwd.Click
        Response.Redirect("ForgotPassword.html")
    End Sub
End Class

