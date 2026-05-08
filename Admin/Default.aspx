<%@ Page Language="VB" AutoEventWireup="false" CodeFile="index.html.vb" Inherits="Admin_Default" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Vs Jewelcast - Admin</title>
    <meta http-equiv="Content-Type" content="text/html; charset=iso-8859-1" />
    <link rel="shortcut icon" type="image/x-icon" href="../images/favicon2.ico" />
    <link href="../AdminStyleSheet.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server" defaultbutton="btn_login">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <table width="1003" align="center" cellpadding="0" cellspacing="0">
        <tr>
            <td style="height: 10px;">
            </td>
        </tr>
    </table>
    <table width="1003" align="center" cellpadding="0" cellspacing="0" class="FormBorder">
        <tr>
            <td style="height: 10px" colspan="3">
            </td>
        </tr>
        <tr>
            <td align="left" colspan="3">
                <img src="../AdminImage/vslogo.png" />
            </td>
        </tr>
        <tr>
            <td style="height: 10px;" colspan="3">
                &nbsp;
            </td>
        </tr>
        <tr>
            <td align="center" valign="middle">
                <br />
                <br />
                <br />
                <br />
                <table cellpadding="0" cellspacing="2" class="Tableborder" width="350px">
                    <tr>
                        <td valign="middle">
                            <table cellpadding="0" cellspacing="0" width="350px">
                                <tr>
                                    <td align="left" valign="top" class="textHeading" colspan="3">
                                        Admin Login
                                    </td>
                                </tr>
                                <tr>
                                    <td style="height: 5px;" colspan="3">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td align="center" valign="top" colspan="3">
                                        &nbsp;<asp:Label ID="lblMsg" runat="server" CssClass="ErrorMsg"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="height: 20px;" colspan="3">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td align="center" class="text" valign="middle" width="100%" colspan="3">
                                        <table cellpadding="0" cellspacing="0" width="100%" height="120">
                                            <tr class="text">
                                                <td nowrap="nowrap" align="left" class="textAdmin" valign="top" style="padding-left: 15px"
                                                    width="100px">
                                                    User Name<span style="color: red">*</span>
                                                </td>
                                                <td align="left" class="textAdmin" valign="top" width="20px">
                                                    :
                                                </td>
                                                <td valign="top" align="left" width="230px">
                                                    <asp:TextBox ID="txtUserName" runat="server" Width="180px" CssClass="txtbox_blue"
                                                        TabIndex="1"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvUserName" runat="server" Display="None" CssClass="txtError"
                                                        ErrorMessage="Please Enter User Name" ControlToValidate="txtUserName" SetFocusOnError="True"></asp:RequiredFieldValidator>
                                                    <cc1:ValidatorCalloutExtender ID="vceName" runat="server" TargetControlID="rfvUserName">
                                                    </cc1:ValidatorCalloutExtender>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="left" valign="top" class="textAdmin" style="padding-left: 15px">
                                                    Password<span style="color: red">*</span>
                                                </td>
                                                <td align="left" valign="top" class="textAdmin">
                                                    :
                                                </td>
                                                <td align="left" valign="top">
                                                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" Width="180px" CssClass="txtbox_blue"
                                                        TabIndex="2"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword"
                                                        CssClass="txtError" Display="None" ErrorMessage="Please type your Password here"
                                                        SetFocusOnError="True"></asp:RequiredFieldValidator>
                                                    <cc1:ValidatorCalloutExtender ID="vcePwd" runat="server" TargetControlID="rfvPassword">
                                                    </cc1:ValidatorCalloutExtender>
                                                </td>
                                            </tr>
                                            <tr class="text">
                                                <td colspan="3" style="height: 3px">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="3" align="center" valign="top">
                                                    <asp:Button ID="btn_login" runat="server" TabIndex="3" CssClass="btn" Text="Login"/>
                                                    &nbsp;&nbsp;<asp:Button ID="btn_reset" runat="server" CausesValidation="false" TabIndex="4" CssClass="btn" Text="Reset" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                &nbsp;
            </td>
        </tr>
    </table>
    </form>
</body>
</html>
