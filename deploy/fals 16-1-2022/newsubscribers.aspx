<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="newsubscribers.aspx.cs" Inherits="AGHRPA.newsubscribers" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
<style type="text/css">
        .style4
        {
            width: 789px;
            height: 25px;
        }
        .style5
    {
        height: 34px;
    }
        </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<table align="center"  dir="rtl" width="100%">
        <tr>
            <td align="center" bgcolor="#DFDFDF">
                    <asp:Label ID="Label9" runat="server" 
                        Text="Label" Visible="False"></asp:Label>
                    <asp:Label ID="Label10" runat="server" Text="Label" Visible="False"></asp:Label>
                    <asp:Label ID="Label11" runat="server" Text="Label" Visible="False"></asp:Label>
                    <asp:Label ID="Label7" runat="server" 
                        style="font-size: x-large" 
                        Text="مـشـتـركــيـن جــدد"></asp:Label>
                </td>
        </tr></table>
        <table align="center"  dir="rtl" width="789px">
        <tr>
            <td>
                <asp:Panel ID="Panel1" runat="server" BackColor="#DFDFDF" 
                    GroupingText="سماحية الحجز" Width="100%">
                    <table align="center"   width="100%">
       <tr>
            <td class="style9" colspan="3">
                <table align="center" class="style17" dir="rtl">
                    <tr>
                        <td>
                            أدخل رقم الإشتراك</td>
                        <td>
                            <asp:TextBox ID="TextBox7" runat="server" Height="30px"></asp:TextBox>
                            <asp:Button ID="Button2" runat="server" Text="عرض" Height="30px" 
                                onclick="Button2_Click" />
                        </td>
                       
                    </tr>
                </table>
                </asp:Panel>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Panel ID="Panel2" runat="server" BackColor="#DFDFDF" 
                    GroupingText="بيانات العميل" Width="789px">
                    <table align="center" width="100%" dir="rtl">
                        <tr>
                            <td>
                                الاسـم </td>
                            <td>
                                <asp:TextBox ID="TextBox10" runat="server" Height="30px" Width="200px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
                                    ControlToValidate="TextBox10" ErrorMessage="ادخل الاسم" ForeColor="Maroon" 
                                    ValidationGroup="g1"></asp:RequiredFieldValidator>
                            </td>
                            <td>
                                المنطقة</td>
                            <td>
                                <asp:DropDownList ID="DropDownList1" runat="server" AppendDataBoundItems="True" 
                                    DataSourceID="SqlDataSource1" DataTextField="plc" DataValueField="plc" 
                                    Height="30px" Width="200px">
                                </asp:DropDownList>
                                <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" 
                                    SelectCommand="SELECT [id], [plc] FROM [plac] ORDER BY [plc]">
                                </asp:SqlDataSource>
                                <asp:CompareValidator ID="CompareValidator1" runat="server" 
                                    ControlToValidate="DropDownList1" ErrorMessage="ادخل المنطقة" 
                                    ForeColor="Maroon" Operator="NotEqual" ValidationGroup="g1" 
                                    ValueToCompare="أدخل المنطقة"></asp:CompareValidator>
                            </td>
                        </tr>
                        <tr>
                            <td class="style5">
                                العنوان</td>
                            <td colspan="3" class="style5">
                                <asp:TextBox ID="TextBox11" runat="server" Height="30px" Width="600px"></asp:TextBox>
                                
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" 
                                    ControlToValidate="TextBox11" ErrorMessage="ادخل العنوان" ForeColor="Maroon" 
                                    ValidationGroup="g1"></asp:RequiredFieldValidator>
                                
                            </td>
                        </tr>
                        <tr>
                        <td colspan="3">
                            &nbsp;</td>
                        </tr>
                        <tr>
                            <td>
                                محمول</td>
                            <td>
                                <asp:TextBox ID="TextBox12" runat="server" Height="30px" Width="200px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" 
                                    ControlToValidate="TextBox12" ErrorMessage="ادخل رقم الموبايل" 
                                    ForeColor="Maroon" ValidationGroup="g1"></asp:RequiredFieldValidator>
                            </td>
                            <td>
                                مــنـــزل</td>
                            <td>
                                <asp:TextBox ID="TextBox13" runat="server" Height="30px" Width="200px"></asp:TextBox>
                            </td>
                        </tr>
                        
                        <tr>
                            <td>
                                &nbsp;</td>
                            <td>
                                <asp:Label ID="Label12" runat="server" Font-Size="X-Large" ForeColor="#CC0000" 
                                    Text="Label" Visible="False"></asp:Label>
                            </td>
                            <td>
                                &nbsp;</td>
                            <td align="center">
                                <asp:Button ID="Button1" runat="server" Text="حــــفـــظ" 
                                    onclick="Button1_Click" Enabled="False" ValidationGroup="g1" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </td>
        </tr>
        
                    </table>
                </asp:Panel>
            </td>
        </tr>
        <tr>
            <td>
                <img alt="" class="style4" src="img/down%20agreba.jpg"  width="100%"/></td>
        </tr>
    </table>

</asp:Content>
