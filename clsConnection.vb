Imports Microsoft.VisualBasic
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports System.Threading
Imports System.Globalization
Imports System.Drawing
Imports System.Drawing.Imaging
Imports System.Net.Mail
Imports System.Net.Mail.SmtpClient

Public Class clsConnection
    Private strconn As String

    Public sqlconn As SqlConnection
    Public sqlcmd As SqlCommand
    Public sqlRdr As SqlDataReader
    Public sqlAdap As SqlDataAdapter
    Public ds As DataSet
    Public blnexist As Boolean
    Public intScale As Integer
    Public Shared strOldCultureName As String

    'Initialize constructor
    Public Sub New()
        'strconn = ConfigurationManager.ConnectionStrings("connectionString").ConnectionString
        strconn = System.Configuration.ConfigurationManager.AppSettings("keyConn").ToString()
        strOldCultureName = CultureInfo.CurrentCulture.Name
    End Sub
    '----------------------------------------------------------------------------------------
    'Function Name: ChangeCurrentDate()
    'Purpose      : Change system date with the Uk Culture
    '----------------------------------------------------------------------------------------
    Public Sub ChangeCurrentDate()
        Thread.CurrentThread.CurrentCulture = New CultureInfo("en-GB")
    End Sub
    '----------------------------------------------------------------------------------------
    'Function Name: RestoreDate()
    'Purpose      : Restore Date with the original Culture
    '----------------------------------------------------------------------------------------
    Public Sub RestoreDate()
        Thread.CurrentThread.CurrentCulture = New CultureInfo(strOldCultureName)
    End Sub
    'Open Sql Connection
    Public Sub OpenConnection()
        If Not sqlconn Is Nothing Then
            If sqlconn.State = ConnectionState.Open Then CloseConnection()
        End If
        sqlconn = New SqlConnection
        sqlcmd = New SqlCommand
        sqlcmd.Connection = sqlconn
        'strconn = ConfigurationSettings.AppSettings("conn")
        sqlconn.ConnectionString = strconn
        sqlconn.Open()
    End Sub
    'Close Sql Connection
    Public Sub CloseConnection()
        sqlcmd.Dispose()
        sqlconn.Close()
        sqlconn.Dispose()
    End Sub
    ' Function for Counting Records from Perticular Table'''''''
    ' Parameters for the Function
    ' 1) spName as String = Sql Stored Procedure Name
    ' 2) cmdparam() as SqlParameter = Contain collecton of SqlParameters use in store procedure
    '---By Kejal
    Public Function ReturnScaler(ByVal spName As String, ByVal ParamArray cmdparam() As SqlParameter) As Integer
        OpenConnection()
        sqlcmd.CommandType = CommandType.StoredProcedure
        sqlcmd.CommandText = spName
        sqlcmd.Connection = sqlconn
        If IsDBNull(cmdparam) = False Then
            Dim parm As SqlParameter
            For Each parm In cmdparam
                sqlcmd.Parameters.Add(parm)
            Next parm
        End If
        intScale = sqlcmd.ExecuteScalar()
        CloseConnection()
        Return intScale
    End Function
    ' Function for Execute DML statements using Data Adapter
    ' Parameters for the Function
    ' 1) spName as String = Sql Stored Procedure Name and pass relevant parameter
    ' 2) cmdparam() as SqlParameter = Contain collecton of SqlParameters use in store procedure
    '---By Kejal
    Public Sub ExecuteDA(ByVal spName As String, ByVal ParamArray cmdparam() As SqlParameter)
        OpenConnection()
        sqlcmd.CommandType = CommandType.StoredProcedure
        sqlcmd.CommandText = spName
        sqlcmd.Connection = sqlconn
        If IsDBNull(cmdparam) = False Then
            Dim parm As SqlParameter
            For Each parm In cmdparam
                sqlcmd.Parameters.Add(parm)
            Next parm
        End If
        sqlAdap = New SqlDataAdapter(sqlcmd)
        ds = New DataSet
        sqlAdap.Fill(ds)
        ds.AcceptChanges()
        CloseConnection()
    End Sub
    Public Function CheckExistUserId(ByVal strCmd As String, ByVal strValue As String, ByVal UserId As String) As Boolean
        Call OpenConnection()
        blnexist = False
        sqlcmd.Connection = sqlconn
        sqlcmd.CommandType = CommandType.Text
        sqlcmd.CommandText = strCmd
        sqlRdr = sqlcmd.ExecuteReader
        While (sqlRdr.Read())
            'If (sqlRdr("CategoryName").ToString().Trim.ToLower = strValue.Trim.ToLower) Then
            If (sqlRdr(UserId).ToString().Trim.ToLower = strValue.Trim.ToLower) Then
                blnexist = True
                Exit While
            End If
        End While
        sqlRdr.Close()
        Call CloseConnection()
        If blnexist = True Then
            Return True
        Else
            Return False
        End If
    End Function
    ' Function for Execute DML statements using Execute non query
    ' Parameters for the Function
    ' 1) spName as String = Sql Stored Procedure Name and pass relevant parameter
    ' 2) cmdparam() as SqlParameter = Contain collecton of SqlParameters use in store procedure
    '---By Kejal
    Public Sub ExecuteDR(ByVal spName As String, ByVal ParamArray cmdparam() As SqlParameter)
        OpenConnection()
        sqlcmd.CommandType = CommandType.StoredProcedure
        sqlcmd.CommandText = spName
        sqlcmd.Connection = sqlconn
        If IsDBNull(cmdparam) = False Then
            Dim parm As SqlParameter
            For Each parm In cmdparam
                sqlcmd.Parameters.Add(parm)
            Next parm
        End If
        sqlcmd.ExecuteNonQuery()
        CloseConnection()
    End Sub
    ' ExecuteNonQueryByStoreProcedure Function for Execute DML statements using Execute non query
    ' Parameters for the Function
    ' 1) spName as String = Sql Stored Procedure Name and pass relevant parameter
    ' 2) cmdparam() as SqlParameter = Contain collecton of SqlParameters use in store procedure
    Public Function ExecuteNonQueryByStoreProcedure(ByVal spName As String, ByVal ParamArray cmdparam() As SqlParameter) As Integer
        OpenConnection()
        sqlcmd.CommandType = CommandType.StoredProcedure
        sqlcmd.CommandText = spName
        sqlcmd.Connection = sqlconn
        If IsDBNull(cmdparam) = False Then
            Dim parm As SqlParameter
            For Each parm In cmdparam
                sqlcmd.Parameters.Add(parm)
            Next parm
        End If
        Dim intResult As Integer
        intResult = sqlcmd.ExecuteNonQuery()
        CloseConnection()
        Return intResult
    End Function
    ' ExecuteNonQueryBySQLQuery Function for Execute DML statements using Execute non query
    ' Parameters for the Function
    Public Function ExecuteNonQueryBySQLQuery(ByVal strSQL As String) As Integer
        OpenConnection()
        sqlcmd.CommandType = CommandType.Text
        sqlcmd.CommandText = strSQL
        sqlcmd.Connection = sqlconn
        Dim intResult As Integer
        intResult = sqlcmd.ExecuteNonQuery()
        CloseConnection()
        Return intResult
    End Function
    ' Function for find maximum record
    ' Parameters for the Function
    ' 1) spName as String = Sql Stored Procedure Name and pass relevant parameter
    ' 2) cmdparam() as SqlParameter = Contain collecton of SqlParameters use in store procedure
    '---By Kejal
    Public Function MaxCheck(ByVal spName As String, ByVal ParamArray cmdparam() As SqlParameter) As Integer
        OpenConnection()
        Dim intMax As Int64
        sqlcmd.CommandType = CommandType.StoredProcedure
        sqlcmd.CommandText = spName
        sqlcmd.Connection = sqlconn
        If IsDBNull(cmdparam) = False Then
            Dim parm As SqlParameter
            For Each parm In cmdparam
                sqlcmd.Parameters.Add(parm)
            Next parm
        End If
        sqlRdr = sqlcmd.ExecuteReader()
        If sqlRdr.Read() = True Then
            If sqlRdr.IsDBNull(0) = False Then
                sqlRdr.Close()
                intMax = sqlcmd.ExecuteScalar() + 1
            Else
                intMax = 1
            End If
        End If
        CloseConnection()
        Return intMax
    End Function
    ' Function for return dataset
    ' Parameters for the Function
    ' 1) spName as String = Sql Stored Procedure Name
    ' 2) Sql parameter
    '---By Kejal
    Public Function ReturnDataSet(ByVal spName As String, ByVal ParamArray cmdparam() As SqlParameter) As DataSet
        Call OpenConnection()
        sqlcmd.CommandType = CommandType.StoredProcedure
        sqlcmd.CommandText = spName
        sqlcmd.Connection = sqlconn
        If IsDBNull(cmdparam) = False Then
            Dim parm As SqlParameter
            For Each parm In cmdparam
                sqlcmd.Parameters.Add(parm)
            Next parm
        End If
        sqlAdap = New SqlDataAdapter(sqlcmd)
        ds = New DataSet
        sqlAdap.Fill(ds)
        Return ds
        Call CloseConnection()
    End Function
    Public Function ReturnDataSet_sql(ByVal strSql As String) As DataSet
        Call OpenConnection()
        sqlAdap = New SqlDataAdapter(strSql, sqlconn)
        ds = New DataSet
        'Call OpenConnection()
        With sqlcmd
            .Connection = sqlconn
            .CommandText = strSql
        End With
        sqlAdap.Fill(ds)
        Call CloseConnection()
        Return ds

    End Function
    ' Function for return data reader
    ' Parameters for the Function
    ' 1) spName as String = Sql Stored Procedure Name
    ' 2) Sql parameter
    '---By Kejal
    Public Function ReturnDataReader(ByVal spName As String, ByVal ParamArray cmdparam() As SqlParameter) As SqlClient.SqlDataReader
        OpenConnection()
        sqlcmd.CommandType = CommandType.StoredProcedure
        sqlcmd.CommandText = spName
        sqlcmd.Connection = sqlconn
        If IsDBNull(cmdparam) = False Then
            Dim parm As SqlParameter
            For Each parm In cmdparam
                sqlcmd.Parameters.Add(parm)
            Next parm
        End If
        sqlRdr = sqlcmd.ExecuteReader(CommandBehavior.Default)
        Return sqlRdr
    End Function
    '''''' Function for Binding any of the Grid '''''''
    '''''' Parameters for the Function
    '''''' 1) spName as String = Sql Stored Procedure Name
    '''''' 2) strTblNm as String = Table Name
    '''''' 3) Dgrid as DataGrid = Data Grid Name in which you want to bind the records
    '''''' 4) strWhereClause as String = This Field is optional, pass as a where clause
    ''''''    e.g WHERE IsActive=1 AND Name='" & strName & "'
    '''''' Returns True If there is some records related to passed Query otherwise False
    Public Function BindGrid(ByVal strSPNm As String, ByVal strTblNm As String, ByRef Dgrid As DataGrid, Optional ByVal strWhereClause As String = "") As Boolean
        Call OpenConnection()
        ds = ReturnDataSet(strSPNm, New SqlParameter("@TblNm", strTblNm), New SqlParameter("@strWhere", strWhereClause))
        If ds.Tables(0).Rows.Count <> 0 Then
            Dgrid.DataSource = ds
            Dgrid.DataBind()
            Return True
        Else
            Return False
        End If
        Call CloseConnection()
    End Function
    Public Function BindGridView(ByVal strSPNm As String, ByVal strTblNm As String, ByRef gView As GridView, Optional ByVal strWhereClause As String = "") As Boolean
        Call OpenConnection()
        ds = ReturnDataSet(strSPNm, New SqlParameter("@TblNm", strTblNm), New SqlParameter("@strWhere", strWhereClause))
        If ds.Tables(0).Rows.Count <> 0 Then
            gView.DataSource = ds
            gView.DataBind()
            Return True
        Else
            gView.DataSource = Nothing
            gView.DataBind()
            Return False
        End If
        Call CloseConnection()
    End Function
    Public Function BindDatalist(ByVal strSPNm As String, ByVal strTblNm As String, ByRef Dgrid As DataList, Optional ByVal strWhereClause As String = "") As Boolean
        Call OpenConnection()
        ds = ReturnDataSet(strSPNm, New SqlParameter("@TblNm", strTblNm), New SqlParameter("@strWhere", strWhereClause))
        If ds.Tables(0).Rows.Count <> 0 Then
            Dgrid.DataSource = ds
            Dgrid.DataBind()
            Return True
        Else
            Return False
        End If
        Call CloseConnection()
    End Function
    '''''' Function for Database Field existancy with specific value '''''''
    '''''' Parameters for the Function
    '''''' 1) strSPNm as String = Sql Stored Procedure Name
    '''''' 2) strTblNm as String = Table Name
    '''''' 3) strField as String = Database Field Name
    '''''' 4) strValue as String = Value 
    '''''' 5) strWhereClause as String = This Field is optional, pass as a where clause
    '''''' Returns True If there is some records related to passed Query otherwise False
    Public Function CheckExistField(ByVal strSPNm As String, ByVal strTblNm As String, ByVal strField As String, ByVal strValue As String, Optional ByVal strAndClause As String = "") As Boolean
        Call OpenConnection()
        'ds = ReturnDataSet(strSPNm, New SqlParameter("@TblNm", strTblNm), New SqlParameter("@strField", strField), New SqlParameter("@strValue", strValue), New SqlParameter("@strAndCond", strWhereClause))
        'If ds.Tables(0).Rows.Count <> 0 Then
        '    Return True
        'Else
        '    Return False
        'End If
        sqlRdr = ReturnDataReader(strSPNm, New SqlParameter("@TblNm", strTblNm), New SqlParameter("@strField", strField), New SqlParameter("@strValue", strValue), New SqlParameter("@strAndCond", strAndClause))
        If sqlRdr.Read() = True Then
            Return True
        Else
            Return False
        End If
        Call CloseConnection()
    End Function

    '''''' Function for Binding any of the Grid '''''''
    '''''' Parameters for the Function
    '''''' 1) ddlAny = Dropdownlist name
    '''''' 2) strTextField = Text field
    '''''' 3) strValueField = Value field
    '''''' 4) spName as String = Sql Stored Procedure Name
    '''''' 5) strTblNm as String = Table Name
    '''''' 6) strWhereClause as String = This Field is optional, pass as a where clause
    '''''' e.g. objConn.BindDropDownList(ddlTest, "AssociateName", "AssociateId", "BindControl", "Associate_mst", "Where IsActive=1")
    Public Function BindDropDownList(ByRef ddlAny As DropDownList, ByVal strTextField As String, ByVal strValueField As String, ByVal strSPNm As String, ByVal strTblNm As String, Optional ByVal strWhereClause As String = "", Optional ByVal strField As String = "") As Boolean
        Dim intCount As Integer

        Call OpenConnection()
        If strField <> "" Then
            ds = ReturnDataSet(strSPNm, New SqlParameter("@Fields", strField), New SqlParameter("@TblNm", strTblNm), New SqlParameter("@strWhere", strWhereClause))
        Else
            ds = ReturnDataSet(strSPNm, New SqlParameter("@TblNm", strTblNm), New SqlParameter("@strWhere", strWhereClause))
        End If
        ddlAny.DataSource = ds
        ddlAny.DataTextField = strTextField
        ddlAny.DataValueField = strValueField
        ddlAny.DataBind()

        ddlAny.Items.Insert(0, New ListItem("- Select -", 0))

        intCount = ddlAny.Items.Count

        'ddlAny.Items.Insert(intCount, New ListItem("Other", intCount))

        'If Trim(strSelected) <> "" Then
        '    ddlAny.SelectedValue = ddlAny.Items.FindByText(strSelected).Value

        '    'ElseIf Trim(strSelected) = "" Then
        '    '    ddlAny.SelectedValue = 0
        'End If
        Call CloseConnection()
    End Function
    Public Function BindCheckboxList(ByRef ddlAny As CheckBoxList, ByVal strTextField As String, ByVal strValueField As String, ByVal strSPNm As String, ByVal strTblNm As String, Optional ByVal strWhereClause As String = "", Optional ByVal strField As String = "") As Boolean


        Call OpenConnection()
        If strField <> "" Then
            ds = ReturnDataSet(strSPNm, New SqlParameter("@Fields", strField), New SqlParameter("@TblNm", strTblNm), New SqlParameter("@strWhere", strWhereClause))
        Else
            ds = ReturnDataSet(strSPNm, New SqlParameter("@TblNm", strTblNm), New SqlParameter("@strWhere", strWhereClause))
        End If
        ddlAny.DataSource = ds
        ddlAny.DataTextField = strTextField
        ddlAny.DataValueField = strValueField
        ddlAny.DataBind()

        'ddlAny.Items.Insert(0, New ListItem("- Select -", 0))
        'intCount = ddlAny.Items.Count
        'ddlAny.Items.Insert(intCount, New ListItem("Other", intCount))

        'If Trim(strSelected) <> "" Then
        '    ddlAny.SelectedValue = ddlAny.Items.FindByText(strSelected).Value

        '    'ElseIf Trim(strSelected) = "" Then
        '    '    ddlAny.SelectedValue = 0
        'End If
        Call CloseConnection()
    End Function
    'Public Function DropDownList1(ByRef ddlAny As DropDownList, ByVal strSPNm As String, ByVal strTblNm As String, Optional ByVal strWhereClause As String = "") As Boolean
    '    Dim intCount As Integer
    '    Dim strTextField, strValueField, strField As String
    '    Call OpenConnection()
    '    'If strField <> "" Then
    '    ds = ReturnDataSet(strSPNm, New SqlParameter("@TblNm", strTblNm), New SqlParameter("@strWhere", strWhereClause))
    '    'Else
    '    '    ds = ReturnDataSet(strSPNm, New SqlParameter("@TblNm", strTblNm), New SqlParameter("@strWhere", strWhereClause))
    '    'End If
    '    ddlAny.DataSource = ds
    '    'ddlAny.DataTextField = strTextField
    '    'ddlAny.DataValueField = strValueField
    '    ddlAny.DataBind()

    '    ddlAny.Items.Insert(0, New ListItem("- Select -", 0))
    '    intCount = ddlAny.Items.Count
    '    'ddlAny.Items.Insert(intCount, New ListItem("Other", intCount))

    '    'If Trim(strSelected) <> "" Then
    '    '    ddlAny.SelectedValue = ddlAny.Items.FindByText(strSelected).Value

    '    '    'ElseIf Trim(strSelected) = "" Then
    '    '    '    ddlAny.SelectedValue = 0
    '    'End If
    '    Call CloseConnection()
    'End Function
    'Set Item Text
    Public Sub SetDropDown(ByVal value As String, ByVal ddlbox As DropDownList)
        Dim item As ListItem
        For Each item In ddlbox.Items
            If value = item.Text Then
                Dim i As Int64 = ddlbox.Items.IndexOf(item)
                ddlbox.SelectedIndex = i
            End If
        Next
    End Sub
    'Set Item Value
    Public Sub SetDropDown_ID(ByVal value As String, ByVal ddlbox As DropDownList)
        Dim item As ListItem
        For Each item In ddlbox.Items
            If value = item.Value Then
                Dim i As Int64 = ddlbox.Items.IndexOf(item)
                ddlbox.SelectedIndex = i
            End If
        Next
    End Sub
    Public Function ExecuteCmd(ByVal strcmd As String) As SqlClient.SqlDataAdapter
        OpenConnection()
        sqlAdap = New SqlDataAdapter(strcmd, sqlconn)
        ds = New DataSet
        ds.Clear()
        sqlAdap.Fill(ds)
        CloseConnection()
        Return sqlAdap
    End Function
    Public Function ReplaceQuotes(ByVal strValue As String, ByVal mode As Integer)
        If Trim(strValue) <> "" Then
            If mode = 0 Then ' Insert , Update
                strValue = Replace(strValue, "'", "`")
                strValue = Replace(strValue, """", "~")
            End If
            If mode = 1 Then  ' retrive from databse
                strValue = Replace(strValue, "`", "'")
                strValue = Replace(strValue, "~", """")
            End If
        End If
        Return strValue
    End Function
    Public Sub SetDropDown_ID1(ByVal value As String, ByVal ddlbox As DropDownList)
        Dim item As ListItem
        For Each item In ddlbox.Items
            If value = item.Value Then
                Dim i As Int64 = ddlbox.Items.IndexOf(item)
                ddlbox.SelectedIndex = i - 1
            End If
        Next
    End Sub

    Public Function SendMail(ByVal mailText As String, ByVal From_displayString As String, Optional ByVal ToAdd As String() = Nothing, Optional ByVal Subject As String = "", Optional ByVal ToCC As String() = Nothing, Optional ByVal ToBCC As String = "", Optional ByVal attach As Attachment = Nothing) As Boolean
        Try
            Dim mailMsg As New Net.Mail.MailMessage
            Dim fromAddress As New Net.Mail.MailAddress("info@vsjewelcast.com", From_displayString)

            mailMsg.From = fromAddress

            For Each ToName As String In ToAdd
                mailMsg.To.Add(ToName)
            Next

            If attach IsNot Nothing Then
                mailMsg.Attachments.Add(attach)
            End If

            mailMsg.Bcc.Add("saurabh@barodaweb.net")

            mailMsg.IsBodyHtml = True
            mailMsg.Priority = MailPriority.High
            mailMsg.Subject = Subject
            mailMsg.Body = mailText.ToString
            'Dim smtp As New Net.Mail.SmtpClient("127.0.0.1", 25)
            'smtp.DeliveryMethod = SmtpDeliveryMethod.PickupDirectoryFromIis

            Dim smtp As New Net.Mail.SmtpClient("127.0.0.1")
            smtp.DeliveryMethod = SmtpDeliveryMethod.Network
            smtp.Send(mailMsg)
            Return True
        Catch ex As Exception
            Return False
        End Try

    End Function
    ' Argument as string in 'dd/MM/yyyy' Format and returns String in Datetime format as 'MM/dd/yyyy'
    Public Function ConvertString_Date(ByVal strDate As String) As Date
        'Dim strDate As String = "31/05/2006"
        Dim dtfi As New Globalization.DateTimeFormatInfo()
        dtfi.ShortDatePattern = "dd/MM/yyyy"
        dtfi.DateSeparator = "/"
        Dim objDate As DateTime = Convert.ToDateTime(strDate, dtfi)
        'Dim strConvertedDate As String = objDate.ToShortDateString()
        Return objDate
    End Function

#Region "Uploading Function"
    Private Function ThumbnailCallback() As Boolean
        Return False
    End Function

    Public Function UploadImage(ByRef FileCntrl As FileUpload, ByVal strPathToUpload As String, ByVal intWidth As Integer, ByVal intHeight As Integer) As Boolean
        Dim imgCat, ImgSmallImg As Image
        Dim dummyCallback As Image.GetThumbnailImageAbort = AddressOf ThumbnailCallback
        imgCat = Image.FromStream(FileCntrl.PostedFile.InputStream)
        imgCat.Save(strPathToUpload)
        ImgSmallImg = imgCat.GetThumbnailImage(intWidth, intHeight, dummyCallback, IntPtr.Zero)
        ImgSmallImg.Save(strPathToUpload)
    End Function
    Public Function UploadPhoto(ByRef FileCntrl As HtmlInputFile, ByVal strPathToUpload As String, ByVal intWidth As Integer, ByVal intHeight As Integer) As Boolean
        Dim imgCat, ImgSmallImg As Image
        Dim dummyCallback As Image.GetThumbnailImageAbort = AddressOf ThumbnailCallback
        imgCat = Image.FromStream(FileCntrl.PostedFile.InputStream)
        imgCat.Save(strPathToUpload)
        ImgSmallImg = imgCat.GetThumbnailImage(intWidth, intHeight, dummyCallback, IntPtr.Zero)
        ImgSmallImg.Save(strPathToUpload)
    End Function
    Public Function Upload(ByRef FileCntrl As HttpPostedFile, ByVal strPathToUpload As String, ByVal intWidth As Integer, ByVal intHeight As Integer) As Boolean
        Dim imgCat, ImgSmallImg As Image
        Dim dummyCallback As Image.GetThumbnailImageAbort = AddressOf ThumbnailCallback
        imgCat = Image.FromStream(FileCntrl.InputStream)
        imgCat.Save(strPathToUpload)
        ImgSmallImg = imgCat.GetThumbnailImage(intWidth, intHeight, dummyCallback, IntPtr.Zero)
        ImgSmallImg.Save(strPathToUpload)
    End Function
#End Region

    Public Function CheckMenuRights(ByVal EmpId As Integer, ByVal PageName As String) As Boolean
        Dim str As String = "select * from MenuRights where EmployeeID='" & EmpId & "' and  MenuId=(select Id from Menu where PageLink='" & PageName & "' and menu.IsActive=1) and IsActive=1"
        Dim ds As New DataSet
        ds = ReturnDataSet_sql(str)
        If ds.Tables(0).Rows.Count > 0 Then
            Return True
        Else
            Return False
        End If
    End Function
End Class

