Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Partial Class Admin_AdminMasterPage
    Inherits System.Web.UI.MasterPage

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            If Session("UserAdmin") <> "" Then
            Else
                Response.Redirect("index.html")
            End If
        End If
    End Sub
End Class

