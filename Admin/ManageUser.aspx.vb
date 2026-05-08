Imports System.IO
Imports System.Data
Imports System.Data.SqlClient
Imports System.Math
Imports System.Drawing
Partial Class ManageUser
    Inherits System.Web.UI.Page
    Dim clsCon As New clsConnection
    Dim ds As New DataSet
    Dim strimage, strattach As String
    Dim str As String = ""
    Dim flag As Integer
    Public Sub clear()
        lblid.Text = ""
        txtemail.Text = ""
        txtname.Text = ""
        txtphone.Text = ""
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        txtname.Focus()
        If Not Page.IsPostBack Then
            ViewState("SortExp") = "Name"
            ViewState("SortOrd") = "ASC"
            ViewState("SortedString") = ""
            BindProducts(ViewState("SortExp"), ViewState("SortOrd"))
        End If
    End Sub
    Private Sub BindProducts(Optional ByVal sortexp As String = "name", Optional ByVal sortord As String = "ASC", Optional ByVal sql As String = "")
        If (sql = "") Then
            ds = clsCon.ReturnDataSet("RetriveData", New SqlParameter("@selectclause", "*"), New SqlParameter("@fromclause", "Member"), _
                    New SqlParameter("@whereclause", "where IsActive=1 order by " + sortexp + " " + sortord))
        Else
            ds = clsCon.ReturnDataSet_sql(sql + " order by " + sortexp + " " + sortord)
        End If
        grd.DataSource = ds
        grd.DataBind()

        lblRecords.Text = ds.Tables(0).Rows.Count
    End Sub

    Protected Sub grd_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles grd.RowCommand
        lblError.Text = ""
        If e.CommandName = "DeleteGroup" Then
            clsCon.ExecuteNonQueryBySQLQuery("Update Member set IsActive=0 where Id='" & e.CommandArgument & "'")
            lblError.Text = "Record Deleted Successfully."
            BindProducts(ViewState("SortExp"), ViewState("SortOrd"))
            clear()
        End If
    End Sub
    Protected Sub grd_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles grd.Sorting
        ViewState("SortExp") = e.SortExpression
        If ViewState("SortOrd") = "ASC" Then
            ViewState("SortOrd") = "DESC"
        Else
            ViewState("SortOrd") = "ASC"
        End If
        If ViewState("SortedString") <> "" Then
            BindProducts(ViewState("SortExp"), ViewState("SortOrd"), ViewState("SortedString"))
        Else
            BindProducts(ViewState("SortExp"), ViewState("SortOrd"))
        End If
    End Sub
    Protected Sub grd_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles grd.PageIndexChanging
        grd.PageIndex = e.NewPageIndex
        If ViewState("SortedString") <> "" Then
            BindProducts(ViewState("SortExp"), ViewState("SortOrd"), ViewState("SortedString"))
        Else
            BindProducts(ViewState("SortExp"), ViewState("SortOrd"))
        End If
    End Sub
    Protected Sub gvCheckboxes_RowCreated(ByVal sender As Object, ByVal e As GridViewRowEventArgs) Handles grd.RowCreated
        If e.Row.RowType = DataControlRowType.DataRow AndAlso (e.Row.RowState = DataControlRowState.Normal OrElse e.Row.RowState = DataControlRowState.Alternate) Then
            Dim chkBxSelect As CheckBox = DirectCast(e.Row.Cells(0).FindControl("cbkSelect"), CheckBox)
            Dim chkBxHeader As CheckBox = DirectCast(Me.Grd.HeaderRow.FindControl("cbkHead"), CheckBox)
            chkBxSelect.Attributes("onclick") = String.Format("javascript:ChildClick(this,'{0}');", chkBxHeader.ClientID())
        End If
    End Sub
    Protected Sub btnReset_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnReset.Click
        clear()
        grd.PageIndex = 0
        BindProducts()
        lblError.Text = ""
        ViewState("SortedString") = ""
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        If (txtname.Text = "" And txtemail.Text = "" And txtphone.Text = "") Then
        Else
            str = "select * from Member where isactive=1"
            If (txtname.Text <> "") Then
                str += " and name like'" & clsCon.ReplaceQuotes(txtname.Text.Trim, 0) & "%'"
            End If
            If (txtphone.Text <> "") Then
                str += " and phone like'" & clsCon.ReplaceQuotes(txtphone.Text.Trim, 0) & "%'"
            End If
            If (txtemail.Text <> "") Then
                str += " and email like'" & clsCon.ReplaceQuotes(txtemail.Text.Trim, 0) & "%'"
            End If
            ViewState("SortedString") = str
            BindProducts(ViewState("SortExp"), ViewState("SortOrd"), ViewState("SortedString"))
        End If
        lblError.Text = ""
    End Sub
    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        ' Looping through all the rows in the GridView
        For Each row As GridViewRow In grd.Rows
            Dim checkbox As CheckBox = CType(row.FindControl("cbkSelect"), CheckBox)
            If checkbox.Checked Then
                flag = flag + 1
                Dim que As Integer = Convert.ToInt32(grd.DataKeys(row.RowIndex).Value)
                lblError.Text = ""
                clsCon.ExecuteNonQueryBySQLQuery("Update Member set IsActive=0 where ID=" & que & "")
            End If
        Next row
        If (flag > 0) Then
            lblError.Text = "Record Deleted Successfully."
            BindProducts(ViewState("SortExp"), ViewState("SortOrd"), ViewState("SortedString"))
            clear()
        Else
            lblError.Text = "Select Record to be Delete"
        End If
    End Sub
    Protected Sub AuthoUser(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim chkbox As CheckBox = CType(sender, CheckBox)
        Dim gvRow As GridViewRow = CType(chkbox.Parent.Parent, GridViewRow)
        If Not gvRow Is Nothing Then
            Dim intIndex As Integer = gvRow.RowIndex
            Dim lblid As Label
            With grd.Rows(intIndex)
                lblid = .FindControl("lblId")
            End With
            If chkbox.Checked = True Then
                clsCon.ExecuteNonQueryBySQLQuery("update member set IsAuthorized=1 where id=" + lblid.Text)
                lblError.Text = "User Activated Successfully."
                BindProducts(ViewState("SortExp"), ViewState("SortOrd"))
            Else
                clsCon.ExecuteNonQueryBySQLQuery("update member set IsAuthorized=0 where id=" + lblid.Text)
                lblError.Text = "User Deactivated Successfully."
                BindProducts(ViewState("SortExp"), ViewState("SortOrd"))
            End If
        End If
    End Sub
End Class
