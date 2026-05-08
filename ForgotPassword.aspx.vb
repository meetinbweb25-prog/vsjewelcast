Imports System.Data
Imports System.Data.SqlClient


Partial Class ForgotPassword
    Inherits System.Web.UI.Page
    Dim clsCon As New clsConnection()
    Dim ds As DataSet

    Protected Sub btnSubmit_Click(sender As Object, e As System.EventArgs) Handles btnSubmit.Click
        Dim pwd As String = ""
        Dim name As String = ""
        ds = New DataSet()
        ds = clsCon.ReturnDataSet("RetriveData", New SqlParameter("@selectclause", "*"), New SqlParameter("@fromclause", "Member"), _
                                                 New SqlParameter("@whereclause", "where IsActive=1 and Email='" & txtEmail.Text & "'"))
    
        If ds.Tables(0).Rows.Count > 0 Then
            pwd = ds.Tables(0).Rows(0).Item("Password").ToString()
            name = ds.Tables(0).Rows(0).Item("Name").ToString()
            clientMail(clsCon.ReplaceQuotes(txtEmail.Text.Trim, 0), pwd, name)
            clear()
            lblMsg.Text = "Password send successfully"
        Else
            lblMsg.Text = "Invalid email address"
        End If
      
    End Sub
    Sub clientMail(ByVal tostr As String, ByVal pwd As String, ByVal name As String)
        Dim strMailHtml As New StringBuilder

        strMailHtml.Append("<!DOCTYPE html PUBLIC '-//W3C//DTD XHTML 1.0 Transitional//EN' 'http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd'>")
        strMailHtml.Append("<html xmlns='http://www.w3.org/1999/xhtml'>")
        strMailHtml.Append("<head>")
        strMailHtml.Append("    <title>Vs Jewelcast</title>")
        strMailHtml.Append("</head>")
        strMailHtml.Append("<body>")
        strMailHtml.Append("    <table width='400' border='0' align='left' cellpadding='0' cellspacing='0' style='border: solid 1px #1d1932;'>")
        strMailHtml.Append("        <tr>")
        strMailHtml.Append("            <td align='left' valign='top' style='height: 86px; border-bottom: solid 1px #1d1932;'")
        strMailHtml.Append("                colspan='3'>")
        strMailHtml.Append("                <img src='http://www.vsjewelcast.com/images/logo.png' alt='Vs Jewelcast' width='400' height='86' />")
        strMailHtml.Append("            </td>")
        strMailHtml.Append("        </tr>")
        strMailHtml.Append("        <tr>")
        strMailHtml.Append("            <td colspan='3' style='height: 20px;'>")
        strMailHtml.Append("                &nbsp;")
        strMailHtml.Append("            </td>")
        strMailHtml.Append("        </tr>")
        strMailHtml.Append("        <tr>")
        strMailHtml.Append("            <td colspan='3' style='height: 20px; padding-left: 10px;'>")
        strMailHtml.Append("                <div style='width: 200px; border-bottom: solid .5px #cccccc; float: left;'>")
        strMailHtml.Append("                    <span style='color: #1A4D81; font-family: Georgia; font-size: 20px;'>Login Information</span>")
        strMailHtml.Append("                </div>")
        strMailHtml.Append("                <div style='width: 140px; float: right;'>")
        strMailHtml.Append("                    <span style='color: #1A4D81; font-family: Georgia; font-size: 16px;'>Date :" & Date.Now.ToString("dd/MM/yyyy") & " </span>")
        strMailHtml.Append("                </div>")
        strMailHtml.Append("            </td>")
        strMailHtml.Append("        </tr>")
        strMailHtml.Append("        <tr>")
        strMailHtml.Append("            <td colspan='3' align='left' style='padding-left: 10px; padding-top: 20px; padding-bottom: 10px;")
        strMailHtml.Append("                padding-right: 10px; font-family: Arial,Helvetica,sans-serif; font-size: 12px;")
        strMailHtml.Append("                color: #575757; text-align: justify;'>")
        strMailHtml.Append("                <p>")
        strMailHtml.Append("                    Dear <span style='color: #1A4D81; font-weight: bold;'>" & name & "</span>,")
        strMailHtml.Append("                    <br />")
        strMailHtml.Append("                    <br />")
        strMailHtml.Append("                    Login Details are as Follow :")
        strMailHtml.Append("                </p>")
        strMailHtml.Append("                <table width='200' border='0' cellspacing='5' summary='Client Information'>")
        strMailHtml.Append("                   ")
        strMailHtml.Append("                    <tr>")
        strMailHtml.Append("                        <th align='left' valign='top' scope='row'>")
        strMailHtml.Append("                            <b>Email </b>")
        strMailHtml.Append("                        </th>")
        strMailHtml.Append("                        <td align='left' valign='top'>")
        strMailHtml.Append("                            <b>:</b>")
        strMailHtml.Append("                        </td>")
        strMailHtml.Append("                        <td align='left' valign='middle'>")
        strMailHtml.Append("                            " & txtEmail.Text & "")
        strMailHtml.Append("                        </td>")
        strMailHtml.Append("                    </tr>")
        strMailHtml.Append("                    <tr>")
        strMailHtml.Append("                        <th align='left' valign='top' scope='row'>")
        strMailHtml.Append("                            <b>Password</b>")
        strMailHtml.Append("                        </th>")
        strMailHtml.Append("                        <td align='left' valign='top'>")
        strMailHtml.Append("                            <b>:</b>")
        strMailHtml.Append("                        </td>")
        strMailHtml.Append("                        <td align='left' valign='middle'>")
        strMailHtml.Append("                            <div style='word-wrap: break-word; width: 250px;'>")
        strMailHtml.Append("                               " & pwd & " </div>")
        strMailHtml.Append("                        </td>")
        strMailHtml.Append("                    </tr>")
        strMailHtml.Append("                </table>")
        strMailHtml.Append("                <br />")
        strMailHtml.Append("                <span style='font-family: Trebuchet MS Arial Verdana; font-size: 15px;'>With Best Regards,")
        strMailHtml.Append("                    <br />")
        strMailHtml.Append("                    <b>VS Jewel Cast</b></span>")
        strMailHtml.Append("                <br />")
        strMailHtml.Append("                <span style='font-family: Verdana; font-size: 12px;'>1st Floor, Darshan Complex,<br />")
        strMailHtml.Append("                    Near B.M. Parikh Hospital,Mandvi,<br />")
        strMailHtml.Append("                    Vadodara, Gujarat, India<br />")
        strMailHtml.Append("                    <br />")
        strMailHtml.Append("                </span><a href='mailto:info@vsjewelcast.com' style='color: #336699; font-family: Arial,Helvetica,sans-serif;")
        strMailHtml.Append("                    font-size: 12px; text-decoration: none;'>Web &nbsp; :&nbsp;</a> <a href='http://www.vsjewelcast.com'")
        strMailHtml.Append("                        style='color: #336699; font-family: Arial,Helvetica,sans-serif; font-size: 12px;")
        strMailHtml.Append("                        text-decoration: none;'>www.vsjewelcast.com</a>")
        strMailHtml.Append("                <br />")
        strMailHtml.Append("                <a href='mailto:info@vsjewelcast.com' style='color: #336699; font-family: Arial,Helvetica,sans-serif;")
        strMailHtml.Append("                    font-size: 12px; text-decoration: none;'>Email : info@vsjewelcast.com</a>")
        strMailHtml.Append("            </td>")
        strMailHtml.Append("        </tr>")
        strMailHtml.Append("    </table>")
        strMailHtml.Append("</body>")
        strMailHtml.Append("</html>")

        Dim toadd1() As String = {tostr}
        clsCon.SendMail(strMailHtml.ToString(), "info@vsjewelcast.com", toadd1, "Vs Jewel Cast")
    End Sub
    Protected Sub btnReset_Click(sender As Object, e As System.EventArgs) Handles btnReset.Click
        clear()
        lblMsg.Text = ""
    End Sub
    Private Sub clear()
        txtEmail.Text = ""
    End Sub

End Class
