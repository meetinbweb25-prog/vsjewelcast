Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Math
Imports System.Drawing
Imports System.Drawing.Imaging
Imports System.Drawing.Drawing2D
Imports System.Text.RegularExpressions
Partial Class Admin_Manage_News
    Inherits System.Web.UI.Page
    Dim clsCon As New clsConnection
    Dim strimage, strattach As String
    Shared img, simg As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        lblMsg.Text = ""
        If Not IsPostBack Then
            If Not Page.IsPostBack Then
                ViewState("SortExp") = "Title"
                ViewState("SortOrd") = "Asc"
                ViewState("SortedString") = ""
                imgLogo.Visible = False
                BindGridNews()
            End If
        End If
    End Sub

    Sub BindGridNews(Optional ByVal sortexp As String = "Title", Optional ByVal sortord As String = "ASC", Optional ByVal sql As String = "")

        If (sql = "") Then
            Dim dset As Data.DataSet
            Dim strSql As String

            strSql = "select * from Manage_News where isactive=1 order by " + sortexp + " "
            dset = clsCon.ReturnDataSet_sql(strSql)

            If dset.Tables(0).Rows.Count > 0 Then
                grdNews.DataSource = dset
                grdNews.DataBind()
            End If
        Else
            Dim dset As Data.DataSet
            dset = clsCon.ReturnDataSet_sql(sql + " order by " + sortexp + " " + sortord)
            If dset.Tables(0).Rows.Count <> 0 Then
                grdNews.DataSource = dset
                grdNews.DataBind()
            End If
        End If
    End Sub

    Sub clearall()
        txtDetail.Text = ""
        txtTitleName.Text = ""
        chkIsDisplay.Checked = False
        imgLogo.Visible = False
        lblId.Text = ""
        lblattach.Visible = False
    End Sub

    Protected Sub grdNews_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles grdNews.RowCommand
        lblMsg.Text = ""
        If e.CommandName = "EditRecord" Then
            clsCon.ds = clsCon.ReturnDataSet("RetriveData", New SqlParameter("@selectclause", "*"), New SqlParameter("@fromclause", "Manage_News"), _
                                           New SqlParameter("@whereclause", " Where Id='" & e.CommandArgument & "' and IsActive=1"))

            If clsCon.ds.Tables(0).Rows.Count > 0 Then

                Dim drow As DataRow
                For Each drow In clsCon.ds.Tables(0).Rows
                    txtTitleName.Text = drow("Title").ToString
                    txtDetail.Text = drow("Description").ToString
                    chkIsDisplay.Checked = drow("IsDisplay").ToString
                    imgLogo.ImageUrl = "../" + drow.Item("Logo").ToString
                    lblattach.Text = drow.Item("Attachment").ToString
                    If imgLogo.ImageUrl <> "../" Then
                        imgLogo.Visible = True
                    End If
                    ViewState("thumbimg") = drow.Item("Logo").ToString
                    ViewState("attach") = drow.Item("Attachment").ToString
                    lblattach.Visible = True
                    lblId.Text = e.CommandArgument.ToString
                Next
            End If
        ElseIf e.CommandName = "DeleteRecord" Then
            lblMsg.Text = ""
            lblMsg.Text = ""
            Dim ds As New DataSet
            Dim flagExist As Integer = 0

            clsCon.ExecuteNonQueryBySQLQuery("Update Manage_News set IsActive=0 where Id=" & e.CommandArgument & "")
            lblMsg.Text = "News Deleted Successfully."
            BindGridNews()
            clearall()
        End If
    End Sub


    Protected Sub grdNews_Sorting(sender As Object, e As GridViewSortEventArgs) Handles grdNews.Sorting
        ViewState("SortExp") = e.SortExpression
        If ViewState("SortOrd") = "ASC" Then
            ViewState("SortOrd") = "DESC"
        Else
            ViewState("SortOrd") = "ASC"
        End If
        If ViewState("SortedString") <> "" Then
            BindGridNews(ViewState("SortExp"), ViewState("SortOrd"), ViewState("SortedString"))
        Else
            BindGridNews(ViewState("SortExp"), ViewState("SortOrd"))
        End If
    End Sub


    Protected Sub grdNews_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles grdNews.PageIndexChanging
        grdNews.PageIndex = e.NewPageIndex
        If ViewState("SortedString") <> "" Then
            BindGridNews(ViewState("SortExp"), ViewState("SortOrd"), ViewState("SortedString"))
        Else
            BindGridNews(ViewState("SortExp"), ViewState("SortOrd"))
        End If
    End Sub

    Protected Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If fupImage.PostedFile.FileName.ToString.Trim <> "" Then
            '---------------------------------------code for image exentsion----------------------------------------------------------------------------------------------------------------------

            Dim ext As String
            ext = Path.GetExtension(fupImage.PostedFile.FileName).ToLower()
            If (ext <> ".jpg") And (ext <> ".jpeg") And (ext <> ".gif") And (ext <> ".png") And (ext <> ".bmp") Then
                lblMsg.Text = "Please select  jpg or gif or png or bmp Images only"
                fupImage.Focus()
                Exit Sub
            End If
            '-----------for image------------------
            ' Fuploadprodimg.SaveAs(Server.MapPath("../rowcast/original/") + Fuploadprodimg.FileName)
            strimage = "News/Images/" + fupImage.FileName
            clsCon.UploadImage(fupImage, Server.MapPath("../" + strimage), 214, 143)
        Else
            If ViewState("thumbimg") <> "" And (ViewState("thumbimg") IsNot Nothing) Then
                strimage = ViewState("thumbimg")

                ViewState("thumbimg") = ""
                'Else
                '    lblMsg.Text = "Please Insert Image"
                '    Exit Sub
            End If
        End If
        If fupattach.PostedFile.FileName.ToString.Trim <> "" Then
            '---------------------------------------code for image exentsion----------------------------------------------------------------------------------------------------------------------

            Dim ext1 As String
            ext1 = Path.GetExtension(fupattach.PostedFile.FileName).ToLower()
            If (ext1 <> ".doc") And (ext1 <> ".pdf") And (ext1 <> ".txt") And (ext1 <> ".docx") And (ext1 <> ".xls") And (ext1 <> ".xlsx") And (ext1 <> ".ppt") Then
                lblMsg.Text = "Please select valid document"
                fupattach.Focus()
                Exit Sub
            End If
            strattach = "News/Attach/" + fupattach.FileName
            fupattach.SaveAs(Server.MapPath("../" + strattach))

        Else
            If ViewState("attach") <> "" And (ViewState("attach") IsNot Nothing) Then
                strattach = ViewState("attach")
                ViewState("attach") = ""
                'Else
                '    lblMsg.Text = "Please Insert Document"
                '    Exit Sub
            End If
        End If


        Dim createDate As DateTime = DateTime.Parse(DateTime.Now.ToString("dd/MM/yyyy"), Globalization.CultureInfo.CreateSpecificCulture("en-CA"))

        Try
            If lblId.Text = "" Then

                If clsCon.CheckExistField("CheckExistField", "Manage_News", "Title", clsCon.ReplaceQuotes(txtTitleName.Text, 0), "and IsActive=1") Then
                    lblMsg.Visible = True
                    lblMsg.Text = "This News Already Exist."
                    Exit Sub
                    'ElseIf clsCon.CheckExistField("CheckExistField", "ManageNewsandEvents", "Sequence", txtDisplaySequnce.Text, "and IsActive=1") Then
                    '    lblMsg.Visible = True
                    '    lblMsg.Text = "This Display Order is Already Exist."
                    '    Exit Sub
                Else
                    clsCon.ExecuteDA("InsertUpdateNews", New SqlParameter("@Id", 0), _
                                       New SqlParameter("@Title", txtTitleName.Text), _
                                       New SqlParameter("@Description", txtDetail.Text.Trim), _
                                       New SqlParameter("@IsDisplay", chkIsDisplay.Checked), _
                                       New SqlParameter("@Logo", strimage), _
                                       New SqlParameter("@Attachment", strattach), _
                                       New SqlParameter("@Sequence", "1111"), _
                                       New SqlParameter("@CreateDate", createDate), _
                                       New SqlParameter("@IsActive", 1))
                    lblMsg.Text = "News Added Successfully."
                    BindGridNews()
                    clearall()
                End If
            Else
                If clsCon.CheckExistField("CheckExistField", "Manage_News", "Title", clsCon.ReplaceQuotes(txtTitleName.Text, 0), "and IsActive=1 and Id<>'" & lblId.Text & "'") Then
                    lblMsg.Visible = True
                    lblMsg.Text = "This News Already Exist."
                    Exit Sub
                    'ElseIf clsCon.CheckExistField("CheckExistField", "ManageNewsandEvents", "Sequence", txtDisplaySequnce.Text, "and IsActive=1  and NewsId<>'" & lblId.Text & "' ") Then
                    '    lblMsg.Visible = True
                    '    lblMsg.Text = "This Display Order is Already Exist."
                    '    Exit Sub
                Else
                    clsCon.ExecuteDA("InsertUpdateNews", New SqlParameter("@Id", lblId.Text), _
                                       New SqlParameter("@Title", txtTitleName.Text), _
                                       New SqlParameter("@Description", txtDetail.Text.Trim), _
                                       New SqlParameter("@IsDisplay", chkIsDisplay.Checked), _
                                       New SqlParameter("@Logo", strimage), _
                                       New SqlParameter("@Sequence", "11111"), _
                                       New SqlParameter("@Attachment", strattach), _
                                        New SqlParameter("@CreateDate", createDate), _
                                       New SqlParameter("@IsActive", 1))
                    lblMsg.Text = "News Updated Successfully."
                    BindGridNews()
                    clearall()
                End If
            End If
        Catch ex As Exception
            lblMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        clearall()
        lblMsg.Text = ""
        BindGridNews()
    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Dim str As String = ""
        str = "select * from Manage_News"

        If txtTitleName.Text.Trim <> "" Then
            str += " where Title like ('" & clsCon.ReplaceQuotes(txtTitleName.Text, 0) & "%')"
        End If
        ViewState("SortedString") = str
        BindGridNews(ViewState("SortExp"), ViewState("SortOrd"), ViewState("SortedString"))
        clearall()
    End Sub
End Class
