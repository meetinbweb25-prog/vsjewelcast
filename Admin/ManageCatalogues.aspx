<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/AdminMasterPage.master" AutoEventWireup="false"
    CodeFile="ManageCatalogues.html.vb" Inherits="ManageCatalogues" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript">
        var TotalChkBx;
        var Counter;

        window.onload = function() {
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
    </script>

    <table width="1000" align="center" cellpadding="0" cellspacing="0">
        <tr>
            <td align="center" valign="top">
                <table cellpadding="0" cellspacing="0" class="Tableborder" width="100%">
                    <tr>
                        <td valign="middle">
                            <table cellpadding="0" cellspacing="0" width="100%">
                                <tr>
                                    <td colspan="2" align="left" class="textHeading">
                                        Manage Catalogues
                                    </td>
                                    <td align="right" class="textHeading" style="text-align: right; padding-right: 10px;
                                        font-size: 15px; font-family: Arial;">
                                        No. of Records :
                                        <asp:Label runat="server" ID="lblRecords"></asp:Label>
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
                                        <table cellpadding="2" cellspacing="4" width="100%">
                                            <tr class="text">
                                                <td nowrap="nowrap" align="left" class="textAdmin" valign="top" style="padding-left: 15px"
                                                    width="70">
                                                    Title<span style="color: red">*</span>
                                                </td>
                                                <td align="left" class="textAdmin" valign="top" width="20">
                                                    :
                                                </td>
                                                <td valign="top" align="left" width="">
                                                    <asp:TextBox ID="txttitle" runat="server" Width="300px" CssClass="txtbox_blue " TabIndex="1"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvOldPassword" runat="server" Display="None" CssClass="txtError"
                                                        SetFocusOnError="true" ErrorMessage="Please Enter Title" ControlToValidate="txttitle"></asp:RequiredFieldValidator>
                                                    <cc1:ValidatorCalloutExtender ID="vceOldPwd" runat="server" TargetControlID="rfvOldPassword">
                                                    </cc1:ValidatorCalloutExtender>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="left" valign="top" class="textAdmin" style="padding-left: 15px">
                                                    Attachment<span style="color: red">*</span>
                                                </td>
                                                <td align="left" valign="top" class="textAdmin">
                                                    :
                                                </td>
                                                <td align="left" valign="top">
                                                    <asp:FileUpload ID="fuploadAttach" runat="server" Width="240px" CssClass="txtbox_blue" />
                                                    <asp:Literal ID="Literal1" runat="server"></asp:Literal>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="left" valign="top" class="textAdmin" style="padding-left: 15px">
                                                    Photo<span style="color: red">*</span>
                                                </td>
                                                <td align="left" valign="top" class="textAdmin">
                                                    :
                                                </td>
                                                <td align="left" valign="top">
                                                    <asp:FileUpload ID="Fuploadprodimg" runat="server" Width="240px" CssClass="txtbox_blue" />
                                                    <asp:Image ID="Image1" runat="server" Height="200" Width="200" ImageAlign="Top" Visible="false" />
                                                &nbsp;( Width * Height - 214 *143 )</td>
                                            </tr>
                                            <%--<tr>
                                                <td align="left" valign="top" class="textAdmin" style="padding-left: 15px">
                                                    &nbsp;
                                                </td>
                                                <td align="left" valign="top" class="textAdmin">
                                                    &nbsp;
                                                </td>
                                                <td align="left" valign="top">
                                                    <asp:Image ID="Image2" runat="server" Height="200" Width="200" />
                                                </td>
                                            </tr>--%>
                                            <tr class="text">
                                                <td colspan="3" style="height: 3px">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="3" align="left" valign="top">
                                                    <asp:Label ID="lblid" runat="server" Style="display: none;"></asp:Label>
                                                    <asp:Button ID="btnDelete" runat="server" CssClass="btn" Text="Delete Selected" TabIndex="7"
                                                        CausesValidation="false" Style="margin-left: 5px;" /><asp:Button ID="btnSubmit" runat="server"
                                                            CssClass="btn" Text="Submit" TabIndex="4" Style="margin-left: 240px;" />
                                                    &nbsp;&nbsp;<asp:Button ID="btnReset" runat="server" CssClass="btn" Text="Reset"
                                                        TabIndex="5" CausesValidation="false" />
                                                    &nbsp;&nbsp;<asp:Button ID="btnSearch" runat="server" CssClass="btn" Text="Search"
                                                        TabIndex="6" CausesValidation="false" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="center" colspan="3">
                                                    <asp:Panel ID="pnl" runat="server">
                                                        <table cellpadding="0" cellspacing="0" width="100%">
                                                            <tr>
                                                                <td align="center">
                                                                    <asp:GridView ID="grd" runat="server" AutoGenerateColumns="False" GridLines="None"
                                                                        AllowPaging="True" CssClass="mGrid" PagerStyle-CssClass="pgr" EmptyDataText="No Record"
                                                                        ShowFooter="False" AlternatingRowStyle-CssClass="alt" AllowSorting="True" Width="100%"
                                                                        HeaderStyle-CssClass="hdrCss" DataKeyNames="Id">
                                                                        <Columns>
                                                                            <asp:TemplateField HeaderText="ImageId" Visible="false">
                                                                                <ItemStyle HorizontalAlign="Left" />
                                                                                <HeaderStyle HorizontalAlign="Left" />
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblId" runat="server" Text='<%# Bind("Id") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField>
                                                                                <HeaderTemplate>
                                                                                    <asp:CheckBox ID="cbkHead" runat="server" onclick="javascript:HeaderClick(this);" />
                                                                                </HeaderTemplate>
                                                                                <ItemTemplate>
                                                                                    <asp:CheckBox ID="cbkSelect" runat="server" />
                                                                                </ItemTemplate>
                                                                                <ItemStyle Width="40" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                                <HeaderStyle VerticalAlign="Middle" HorizontalAlign="Center" Width="20" />
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="SrNo">
                                                                                <ItemTemplate>
                                                                                    <%#Container.DataItemIndex + 1%>
                                                                                </ItemTemplate>
                                                                                <ItemStyle Width="40" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="Image">
                                                                                <ItemStyle HorizontalAlign="center" VerticalAlign="Middle" Height="130" Width="130" />
                                                                                <HeaderStyle HorizontalAlign="center" />
                                                                                <ItemTemplate>
                                                                                    <asp:Image ID="lblImage" runat="server" ImageUrl='<%# "~/" + Eval("photo")%>'
                                                                                        Width="120" Height="120" ImageAlign="middle" />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="Title" SortExpression="Name">
                                                                                <ItemStyle HorizontalAlign="center" VerticalAlign="Middle" />
                                                                                <HeaderStyle HorizontalAlign="center" />
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblCat" runat="server" Text='<%# Bind("Name") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                             <asp:TemplateField HeaderText="Download" SortExpression="Hitcounter">
                                                                                <ItemStyle HorizontalAlign="center" VerticalAlign="Middle" Width="100" />
                                                                                <HeaderStyle HorizontalAlign="center" />
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblHit" runat="server" Text='<%# Bind("Hitcounter") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="Action">
                                                                                <ItemStyle HorizontalAlign="Center" Width="150px" />
                                                                                <ItemTemplate>
                                                                                    <asp:LinkButton ID="lnkbtnEdit" runat="server" Text="Edit" CommandArgument='<%# Bind("ID") %>'
                                                                                        CausesValidation="false" CssClass="linkCss" CommandName="EditGroup"></asp:LinkButton>
                                                                                    |
                                                                                    <asp:LinkButton ID="lnkbtnDelete" runat="server" Text="Delete" CommandArgument='<%# Bind("ID") %>'
                                                                                        CausesValidation="false" CommandName="DeleteGroup" CssClass="linkCss" OnClientClick="javascript:return window.confirm('Are You Sure You Want To Delete?')"></asp:LinkButton>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                        </Columns>
                                                                        <HeaderStyle ForeColor="#FFFFFF" Font-Underline="false" />
                                                                        <EmptyDataTemplate>
                                                                            <asp:Label ID="lblError" runat="server" Text="Record Not Found."></asp:Label>
                                                                        </EmptyDataTemplate>
                                                                    </asp:GridView>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </asp:Panel>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>
