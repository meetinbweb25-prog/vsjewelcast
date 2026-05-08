<%@ Page Language="VB" MasterPageFile="~/Admin/AdminMasterPage.master" AutoEventWireup="false"
    CodeFile="ChangePassword.html.vb" Inherits="Admin_ChangePassword" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <table width="980" align="center" cellpadding="0" cellspacing="0">
        <tr>
            <td style="height: 10px" colspan="3">
            </td>
        </tr>
        <tr>
            <td style="height: 10px" colspan="3">
                &nbsp;
            </td>
        </tr>
        <tr>
            <td align="center" valign="middle">
                <br />
                <br />
                <br />
                <br />
                <table cellpadding="0" cellspacing="0" class="Tableborder" width="400px">
                    <tr>
                        <td valign="middle">
                            <table cellpadding="0" cellspacing="0" width="400px">
                                <tr>
                                    <td colspan="3" align="center" class="textHeading">
                                        Change Password
                                    </td>
                                </tr>
                                <tr>
                                    <td style="height: 20px;" colspan="3">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td align="center" valign="top" colspan="3">
                                        <asp:Label ID="lblError" runat="server" CssClass="ErrorMsg"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="height: 20px;" colspan="3">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td align="center" class="text" valign="middle" width="100%" colspan="3">
                                        <table cellpadding="2" cellspacing="2" width="100%">
                                            <tr class="text">
                                                <td nowrap="nowrap" align="left" class="textAdmin" valign="top" style="padding-left: 15px"
                                                    width="150">
                                                    Old Password <span style="color: red">*</span>
                                                </td>
                                                <td align="left" class="textAdmin" valign="top" width="20">
                                                    :
                                                </td>
                                                <td valign="top" align="left" width="230">
                                                    <asp:TextBox ID="txtOldPassword" runat="server" Width="180px" TextMode="Password"
                                                        CssClass="txtbox_blue " TabIndex="1"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvOldPassword" runat="server" Display="None" CssClass="txtError"
                                                        SetFocusOnError="true" ErrorMessage="Please Enter Old Password" ControlToValidate="txtOldPassword"></asp:RequiredFieldValidator>
                                                    <cc1:ValidatorCalloutExtender ID="vceOldPwd" runat="server" TargetControlID="rfvOldPassword">
                                                    </cc1:ValidatorCalloutExtender>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="left" valign="top" class="textAdmin" style="padding-left: 15px">
                                                    New Password <span style="color: red">*</span>
                                                </td>
                                                <td align="left" valign="top" class="textAdmin">
                                                    :
                                                </td>
                                                <td align="left">
                                                    <asp:TextBox ID="txtNewPassword" runat="server" TextMode="Password" Width="180px"
                                                        CssClass="txtbox_blue " TabIndex="2"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvNewPassword" runat="server" ControlToValidate="txtNewPassword"
                                                        CssClass="txtError" Display="None" ErrorMessage="Please Enter New Password "
                                                        SetFocusOnError="True"></asp:RequiredFieldValidator>
                                                    <cc1:ValidatorCalloutExtender ID="vceNewPwd" runat="server" TargetControlID="rfvNewPassword">
                                                    </cc1:ValidatorCalloutExtender>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="left" valign="top" class="textAdmin" style="padding-left: 15px">
                                                    Confirm Password <span style="color: red">*</span>
                                                </td>
                                                <td align="left" valign="top" class="textAdmin">
                                                    :
                                                </td>
                                                <td align="left">
                                                    <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password" Width="180px"
                                                        CssClass="txtbox_blue " TabIndex="3"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvConfirmPassword" runat="server" ControlToValidate="txtConfirmPassword"
                                                        CssClass="txtError" Display="None" ErrorMessage="Please Enter Confirm Password"
                                                        SetFocusOnError="True"></asp:RequiredFieldValidator>
                                                    <asp:CompareValidator ID="cvPwd" runat="server" ControlToCompare="txtNewPassword"
                                                        ControlToValidate="txtConfirmPassword" Display="None" ErrorMessage="Please Enter Password as New Password"
                                                        SetFocusOnError="True"></asp:CompareValidator>
                                                    <cc1:ValidatorCalloutExtender ID="vceConfirmPwd" runat="server" TargetControlID="rfvConfirmPassword">
                                                    </cc1:ValidatorCalloutExtender>
                                                    <cc1:ValidatorCalloutExtender ID="ValidatorCalloutExtender4" runat="server" TargetControlID="cvPwd">
                                                    </cc1:ValidatorCalloutExtender>
                                                </td>
                                            </tr>
                                            <tr class="text">
                                                <td colspan="3" style="height: 3px">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="3" align="center" valign="top">
                                                    <asp:Button ID="btn_confirm" runat="server" TabIndex="4" CssClass="btn" Text="Submit"/>
                                                    &nbsp;&nbsp;<asp:Button ID="btn_reset" runat="server" CausesValidation="false" TabIndex="5" CssClass="btn" Text="Reset"/>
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
                &nbsp;
            </td>
        </tr>
    </table>
</asp:Content>
