<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/AdminMasterPage.master" AutoEventWireup="false" CodeFile="Manage_News.html.vb" Inherits="Admin_Manage_News" %>

<%@ Register Assembly="FreeTextBox" Namespace="FreeTextBoxControls" TagPrefix="FTB" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%--<script type="text/javascript">
        var TotalChkBx;
        var Counter;

        window.onload = function () {
            //Get total no. of CheckBoxes in side the GridView.
            TotalChkBx = parseInt('<%= Grd.Rows.Count %>');

            //Get total no. of checked CheckBoxes in side the GridView.
            Counter = 0;
        }

        function HeaderClick(CheckBox) {
            //Get target base & child control.
            var TargetBaseControl =
       document.getElementById('<%= Grd.ClientID %>');
            var TargetChildControl = "cbkSelect"

            //Get all the control of the type INPUT in the base control.
            var Inputs = TargetBaseControl.getElementsByTagName("input");

            //Checked/Unchecked all the checkBoxes in side the GridView.
            for (var n = 0; n < Inputs.length; ++n)
                if (Inputs[n].type == 'checkbox' &&
                Inputs[n].id.indexOf(TargetChildControl, 0) >= 0)
                    Inputs[n].checked = CheckBox.checked;

            //Reset Counter
            Counter = CheckBox.checked ? TotalChkBx : 0;
        }

        function ChildClick(CheckBox, HCheckBox) {
            //get target control.
            var HeaderCheckBox = document.getElementById(HCheckBox);

            //Modifiy Counter; 
            if (CheckBox.checked && Counter < TotalChkBx)
                Counter++;
            else if (Counter > 0)
                Counter--;

            //Change state of the header CheckBox.
            if (Counter < TotalChkBx)
                HeaderCheckBox.checked = false;
            else if (Counter == TotalChkBx)
                HeaderCheckBox.checked = true;
        }
    </script>--%>

    <table width="1000" align="center" cellpadding="2" cellspacing="4" class="Tableborder">
        <tr>
            <td colspan="3" align="left" class="textHeading">Manage News and Events
            </td>
        </tr>
        <tr><td>&nbsp;</td></tr>
        <tr>
            <td colspan="3" align="center">
                <asp:Label ID="lblMsg" runat="server" CssClass="red_title"></asp:Label>
            </td>
        </tr>
        <tr><td>&nbsp;</td></tr>
        <tr>
            <td nowrap="nowrap" align="left" class="textAdmin" valign="top" style="padding-left: 15px"
                                                    width="70">Title<span style="color: Red;">*</span>
            </td>
            <td align="left" class="textAdmin" valign="top" width="20">:
            </td>
            <td valign="top" align="left">
                <asp:TextBox ID="txtTitleName" runat="server" CssClass="txtbox_blue" Width="300px"></asp:TextBox><br />
                <asp:RequiredFieldValidator ID="rfvtitle" runat="server" ErrorMessage="Enter Title"
                    ControlToValidate="txtTitleName" CssClass="ErrorMsg" Display="Dynamic" SetFocusOnError="True"></asp:RequiredFieldValidator>
                <cc1:ValidatorCalloutExtender ID="vcetitle" runat="server" TargetControlID="rfvtitle">
                                                    </cc1:ValidatorCalloutExtender>
            </td>
        </tr>
        <tr>
            <td align="left" valign="top" class="textAdmin" style="padding-left: 15px">Description <span style="color: Red">*</span>
            </td>
            <td align="left" valign="top" class="textAdmin">:
            </td>
            <td align="left" valign="top" class="greytext_small">
                <FTB:FreeTextBox ID="txtDetail" BreakMode="LineBreak" ToolbarLayout="Bold,Italic,Underline,Strikethrough,Superscript,Subscript,RemoveFormat;FontFacesMenu,FontSizesMenu,SymbolsMenu;FontForeColorsMenu,FontForeColorPicker,FontBackColorsMenu,FontBackColorPicker|JustifyLeft,JustifyRight,JustifyCenter,JustifyFull;BulletedList,NumberedList,Indent,Outdent;Cut,Copy,Paste,Delete;InsertDate,InsertTime,InsertTable"
                    runat="Server" Focus="False" AutoGenerateToolbarsFromString="True" Height="300px"
                    Width="650px" ButtonSet="OfficeXP" RenderMode="NotSet" UpdateToolbar="True" UseToolbarBackGroundImage="True" >
                </FTB:FreeTextBox>
                <asp:RequiredFieldValidator ID="rfvdetail" runat="server" ErrorMessage="Enter Detail"
                    ControlToValidate="txtDetail" CssClass="ErrorMsg" Display="Dynamic" SetFocusOnError="True"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td align="left" valign="top" class="textAdmin" style="padding-left: 15px">Image
            </td>
            <td align="left" valign="top" class="textAdmin">:
            </td>
            <td valign="top" align="left">
                <asp:FileUpload ID="fupImage" runat="server" CssClass="txtbox_blue" />&nbsp; <asp:Image ID="imglogo" runat="server" Height="200" Width="200" ImageAlign="Top" Visible="false" />
                                                &nbsp;( Width * Height - 214 *143 )
                <%--<asp:HiddenField ID="hdnImage" runat="server" />--%>
                
            </td>
        </tr>
        <tr>
            <td align="left" valign="top" class="textAdmin" style="padding-left: 15px; width:114px">Select Attachment
            </td>
            <td align="left" valign="top" class="textAdmin">:
            </td>
            <td valign="top" align="left">
                <asp:FileUpload ID="fupattach" runat="server" CssClass="txtbox_blue" />
                <asp:Label ID="lblattach" runat="server" CssClass="txtError"></asp:Label>
               <%-- <asp:HiddenField ID="hdnNsltr1" runat="server" />--%>
            </td>
        </tr>
        <tr>
            <td align="left" valign="top" class="textAdmin" style="padding-left: 15px">Is Display
            </td>
            <td align="left" valign="top" class="textAdmin">:
            </td>
            <td valign="top" align="left">
                <asp:CheckBox ID="chkIsDisplay" runat="server" />
            </td>
        </tr>
        <tr>
            <td colspan="3">&nbsp;
            </td>
        </tr>
        <tr>         
            
            <td colspan="3" align="left" valign="top">
                <asp:Button ID="btnSubmit" runat="server"
                        CssClass="btn" Text="Submit" TabIndex="4" Style="margin-left: 240px;" />
                &nbsp;&nbsp;<asp:Button ID="btnReset" runat="server" CssClass="btn" Text="Reset"
                    TabIndex="5" CausesValidation="false" />
                &nbsp;&nbsp;<asp:Button ID="btnSearch" runat="server" CssClass="btn" Text="Search"
                    TabIndex="6" CausesValidation="false" />
                <asp:Label ID="lblId" runat="server" Visible="false" class="greytext_small"></asp:Label>
                <asp:Label ID="lblstr" runat="server" Text=""></asp:Label>
            </td>
        </tr>
        <tr>
            <td align="center" colspan="3">
                <!-- grid display starts -->
                <asp:Panel ID="pnl" runat="server">
                    <table cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td>
                                <asp:GridView ID="grdNews" runat="server" AutoGenerateColumns="False" GridLines="None" AllowPaging="True" CssClass="mGrid" PagerStyle-CssClass="pgr" EmptyDataText="No Record"
                                    ShowFooter="False" AlternatingRowStyle-CssClass="alt" AllowSorting="True" Width="100%" HeaderStyle-CssClass="hdrCss">
                                    <Columns>
                                        <asp:TemplateField HeaderText="NewsId" SortExpression="NewsId" Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNewsId" runat="server" Text='<%# Bind("Id")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Title" SortExpression="Title">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTitle" runat="server" CssClass="altgrid" Text='<%# bind("Title") %>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Left" />
                                            <HeaderStyle HorizontalAlign="Left" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="IsDisplay" SortExpression="IsDisplay" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblIsDisplay" CssClass="altgrid" runat="server" Text='<%# bind("IsDisplay") %>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkBtnEdit" runat="server" CausesValidation="false" CommandArgument='<%# Bind("Id") %>'
                                                    CommandName="EditRecord" CssClass="linkCss" Text="Edit"></asp:LinkButton>
                                                |
                                <asp:LinkButton ID="lnkBtnDelete" runat="server" CausesValidation="false" CommandArgument='<%# Bind("Id")%>'
                                    CommandName="DeleteRecord" CssClass="linkCss" OnClientClick="javascript:return window.confirm('Are you sure you want to delete?')"
                                    Text="Delete"></asp:LinkButton>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Left" Width="11%" />
                                            <HeaderStyle HorizontalAlign="Left" />
                                        </asp:TemplateField>
                                    </Columns>
                                    <HeaderStyle ForeColor="#FFFFFF" Font-Underline="false" />
                                    <EmptyDataTemplate>
                                        <asp:Label ID="textAdmin" runat="server" Text="Record not found."></asp:Label>
                                    </EmptyDataTemplate>
                                </asp:GridView>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
                <!-- grid display ends -->
            </td>
        </tr>
    </table>
</asp:Content>

