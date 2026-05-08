Imports System.IO
Imports System.Data
Imports System.Data.SqlClient
Imports System.Math
Imports System.Drawing
Partial Class ManageRowcast
    Inherits System.Web.UI.Page
    Dim clsCon As New clsConnection
    Dim ds As New DataSet
    Dim strthumbimage, strcanvasimage, stroriginalimage As String
    Dim str As String = ""
    Dim flag As Integer
    Public Sub clear()
        lblid.Text = ""
        txttitle.Text = ""
        Image1.ImageUrl = ""
        Image1.Visible = False
        ViewState("SortedString") = ""
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        txttitle.Focus()
        If Not Page.IsPostBack Then
            ViewState("SortExp") = "Name"
            ViewState("SortOrd") = "ASC"
            ViewState("SortedString") = ""
            BindProducts(ViewState("SortExp"), ViewState("SortOrd"))
        End If
    End Sub
    Private Sub BindProducts(Optional ByVal sortexp As String = "name", Optional ByVal sortord As String = "ASC", Optional ByVal sql As String = "")
        If (sql = "") Then
            ds = clsCon.ReturnDataSet("RetriveData", New SqlParameter("@selectclause", "*"), New SqlParameter("@fromclause", "Rowcast"), _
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
        If e.CommandName = "EditGroup" Then
            ds = clsCon.ReturnDataSet("RetriveData", New SqlParameter("@selectclause", "*"), New SqlParameter("@fromclause", "Rowcast"), _
                    New SqlParameter("@whereclause", "where IsActive=1 and Id=" + e.CommandArgument))
            If ds.Tables(0).Rows.Count > 0 Then
                lblid.Text = e.CommandArgument.ToString
                txttitle.Text = ds.Tables(0).Rows(0).Item("name")
                Image1.Visible = True
                Image1.ImageUrl = "../" + ds.Tables(0).Rows(0).Item("originalphoto")

                ViewState("thumbimg") = ds.Tables(0).Rows(0).Item("thumbphoto")
                ViewState("canvasimg") = ds.Tables(0).Rows(0).Item("canvasphoto")
                ViewState("prodimg") = ds.Tables(0).Rows(0).Item("originalphoto")
                ViewState("date") = ds.Tables(0).Rows(0).Item("date")
            End If
        ElseIf e.CommandName = "DeleteGroup" Then
            clsCon.ExecuteNonQueryBySQLQuery("Update Rowcast set IsActive=0 where Id='" & e.CommandArgument & "'")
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
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        If txttitle.Text <> "" Then
            str = "select * from Rowcast where isactive=1"
            If (txttitle.Text <> "") Then
                str += " and name like'" & clsCon.ReplaceQuotes(txttitle.Text.Trim, 0) & "%'"
            End If
            ViewState("SortedString") = str
            BindProducts(ViewState("SortExp"), ViewState("SortOrd"), ViewState("SortedString"))
        End If
        lblError.Text = ""
    End Sub

    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click

        'for image
        '------------------------------------
        If Fuploadprodimg.PostedFile.FileName.ToString.Trim <> "" Then
            '---------------------------------------code for image exentsion----------------------------------------------------------------------------------------------------------------------

            Dim ext As String
            ext = Path.GetExtension(Fuploadprodimg.PostedFile.FileName).ToLower()
            If (ext <> ".jpg") And (ext <> ".jpeg") And (ext <> ".gif") And (ext <> ".png") And (ext <> ".bmp") Then
                lblError.Text = "Please select  jpg or gif or png or bmp Images only"
                Fuploadprodimg.Focus()
                Exit Sub
            End If
            '-----------for original image------------------
            Fuploadprodimg.SaveAs(Server.MapPath("../rowcast/original/") + Fuploadprodimg.FileName)
            stroriginalimage = "rowcast/original/" + Fuploadprodimg.FileName

            '-----------for thumb and canvas image----------------------

            strthumbimage = "rowcast/thumbnail/" + Fuploadprodimg.FileName
            strcanvasimage = "rowcast/canvas/" + Fuploadprodimg.FileName
            '''''''''Create an image object from the uploaded file
            Dim FrontImage As System.Drawing.Image
            FrontImage = System.Drawing.Image.FromStream(Fuploadprodimg.PostedFile.InputStream)
            ''''''''''''''Determine width and height of uploaded image
            Dim UploadedImageWidth As Double = FrontImage.PhysicalDimension.Width
            Dim UploadedImageHeight As Double = FrontImage.PhysicalDimension.Height

            Dim isoscalar, newWidth, newHeight As Double
            Dim isocanvas, newWidth1, newHeight1 As Double

            isoscalar = Min((150 / UploadedImageWidth), (150 / UploadedImageHeight))
            newWidth = isoscalar * UploadedImageWidth
            newHeight = isoscalar * UploadedImageHeight
            clsCon.UploadImage(Fuploadprodimg, Server.MapPath("../rowcast/thumbnail/") + Fuploadprodimg.FileName, newWidth, newHeight)

            'for canvas
            isocanvas = Min((600 / UploadedImageWidth), (600 / UploadedImageHeight))
            newWidth1 = isocanvas * UploadedImageWidth
            newHeight1 = isocanvas * UploadedImageHeight
            clsCon.UploadImage(Fuploadprodimg, Server.MapPath("../rowcast/canvas/") + Fuploadprodimg.FileName, newWidth1, newHeight1)
        Else
            If ViewState("prodimg") <> "" And (ViewState("prodimg") IsNot Nothing) Then
                strthumbimage = ViewState("thumbimg")
                strcanvasimage = ViewState("canvasimg")
                stroriginalimage = ViewState("prodimg")

                ViewState("thumbimg") = ""
                ViewState("canvasimg") = ""
                ViewState("prodimg") = ""
            Else
                lblError.Text = "Please Insert Image"
                Exit Sub
            End If
        End If

        '------------------------------------------

        If lblid.Text = "" Then
            If clsCon.CheckExistField("CheckExistField", "Rowcast", "name", clsCon.ReplaceQuotes(txttitle.Text.Trim, 0), "and IsActive=1") Then
                lblError.Text = "Record Already Exist."
                Exit Sub
            Else
                clsCon.ExecuteDA("InsertUpdateRowcast", New SqlParameter("@Id", 0), _
                                                     New SqlParameter("@Name", clsCon.ReplaceQuotes(txttitle.Text.Trim, 0)), _
                                                     New SqlParameter("@OriginalPhoto", stroriginalimage), _
                                                     New SqlParameter("@ThumbPhoto", strthumbimage), _
                                                     New SqlParameter("@CanvasPhoto", strcanvasimage), _
                                                     New SqlParameter("@Date", Date.Now()), _
                                                     New SqlParameter("@Detail", ""), _
                                                     New SqlParameter("IsActive", 1))
                lblError.Text = "Record Added Successfully."
            End If
        Else
            If clsCon.CheckExistField("CheckExistField", "Rowcast", "name", clsCon.ReplaceQuotes(txttitle.Text.Trim, 0), "and IsActive=1 and Id <>'" & lblid.Text & "'") Then
                lblError.Text = "Record Already Exist."
                ViewState("thumbimg") = strthumbimage
                ViewState("canvasimg") = strcanvasimage
                ViewState("prodimg") = stroriginalimage
                Exit Sub
            Else
                clsCon.ExecuteDA("InsertUpdateRowcast", New SqlParameter("@Id", lblid.Text), _
                                                      New SqlParameter("@Name", clsCon.ReplaceQuotes(txttitle.Text.Trim, 0)), _
                                                     New SqlParameter("@OriginalPhoto", stroriginalimage), _
                                                     New SqlParameter("@ThumbPhoto", strthumbimage), _
                                                     New SqlParameter("@CanvasPhoto", strcanvasimage), _
                                                     New SqlParameter("@Date", ViewState("date")), _
                                                     New SqlParameter("@Detail", ""), _
                                                     New SqlParameter("IsActive", 1))

                lblError.Text = "Record Updated Successfully."
            End If
        End If
        BindProducts(, , ViewState("SortedString"))
        clear()
    End Sub

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        ' Looping through all the rows in the GridView
        For Each row As GridViewRow In grd.Rows
            Dim checkbox As CheckBox = CType(row.FindControl("cbkSelect"), CheckBox)
            If checkbox.Checked Then
                flag = flag + 1
                Dim que As Integer = Convert.ToInt32(grd.DataKeys(row.RowIndex).Value)
                lblError.Text = ""
                clsCon.ExecuteNonQueryBySQLQuery("Update Rowcast set IsActive=0 where ID=" & que & "")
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
End Class
