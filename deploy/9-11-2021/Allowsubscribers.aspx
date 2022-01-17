<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Allowsubscribers.aspx.cs" Inherits="AGHRPA.Allowsubscribers" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
<style type="text/css">
        .style4
        {
            width: 789px;
            height: 25px;
        }
        .style6
        {
            width: 100%;
        }
        .style7
        {
            font-size: medium;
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
                        Text="حاسب ألــي"></asp:Label>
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
                                <asp:TextBox ID="TextBox10" runat="server" Height="30px" Width="200px" 
                                    ReadOnly="True"></asp:TextBox>
                            </td>
                            <td>
                                المنطقة</td>
                            <td>
                                <asp:DropDownList ID="DropDownList2" runat="server" AppendDataBoundItems="True" 
                                    DataSourceID="SqlDataSource1" DataTextField="plc" DataValueField="plc" 
                                    Height="30px" Width="200px">
                                </asp:DropDownList>
                                <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" 
                                    SelectCommand="SELECT [id], [plc] FROM [plac] ORDER BY [plc]">
                                </asp:SqlDataSource>
                                <asp:CompareValidator ID="CompareValidator1" runat="server" 
                                    ControlToValidate="DropDownList2" ErrorMessage="اختر منطقة" 
                                    ForeColor="Maroon" Operator="NotEqual" ValidationGroup="g1" 
                                    ValueToCompare="أدخل المنطقة"></asp:CompareValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                العنوان</td>
                            <td colspan="3">
                                <asp:TextBox ID="TextBox11" runat="server" Height="30px" Width="603px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
                                    ControlToValidate="TextBox11" ErrorMessage="أدخل العنوان" ForeColor="Maroon" 
                                    ValidationGroup="g1"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                محمول</td>
                            <td>
                                <asp:TextBox ID="TextBox12" runat="server" Height="30px" Width="200px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" 
                                    ControlToValidate="TextBox12" ErrorMessage="أدخل رقم المحمول" 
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
                                صلاحية</td>
                            <td>
                                <asp:DropDownList ID="DropDownList1" runat="server" Height="30px" Width="200px">
                                </asp:DropDownList>
                                &nbsp;&nbsp;<asp:CompareValidator ID="CompareValidator2" runat="server" 
                                    ControlToValidate="DropDownList1" ErrorMessage="حدد الصلاحية" 
                                    ForeColor="Maroon" Operator="NotEqual" ValidationGroup="g1" 
                                    ValueToCompare="حدد الصلاحية"></asp:CompareValidator>
                            </td>
                            <td>
                                &nbsp;</td>
                            <td>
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
                                <asp:Button ID="Button1" runat="server" Text="تحديد سماحية" 
                                    onclick="Button1_Click" Enabled="False" ValidationGroup="g1" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </td>
        </tr>
        <tr>
            <td style="text-align: right">
                <asp:Panel ID="Panel3" runat="server" BackColor="#DFDFDF" 
                    GroupingText="جـوابات تم قـطـعــها" Width="100%">
                    <table align="right" class="style6" dir="rtl">
                        <tr>
                            <td>
                                <asp:GridView ID="GridView1" runat="server" 
                BorderColor="#999999" BorderStyle="None" BorderWidth="1px" CellPadding="3" 
                                                    GridLines="Vertical" AutoGenerateColumns="False">
               <AlternatingRowStyle BackColor="#DCDCDC" />
                                                    <Columns>
                                                        <asp:BoundField DataField="dat_hgz" HeaderText="تاريخ الحجز" />
                                                        <asp:BoundField DataField="qunt" HeaderText="الحمولة" />
                                                        <asp:BoundField DataField="ghrpt" HeaderText="الغراب" />
                                    </Columns>
                                                    <FooterStyle BackColor="#CCCCCC" ForeColor="Black" />
                                                    <HeaderStyle BackColor="#B0B0AF" Font-Bold="True" ForeColor="White" />
                                                    <PagerStyle BackColor="#999999" ForeColor="Black" 
                                        HorizontalAlign="Center" BorderColor="White" />
                                                    <RowStyle BackColor="#EEEEEE" ForeColor="Black" />
                                                    <SelectedRowStyle BackColor="#008A8C" Font-Bold="True" 
                                        ForeColor="White" BorderColor="White" />
                                                    <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                                    <SortedAscendingHeaderStyle BackColor="#0000A9" />
                                                    <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                                    <SortedDescendingHeaderStyle BackColor="#000065" />
                </asp:GridView>
                </td>
                        </tr>
                    </table>
                </asp:Panel>
                
            </td>
        </tr>
        <tr>
            <td>
                <asp:Panel ID="Panel4" runat="server" BackColor="#DFDFDF" 
                    GroupingText="جـوابات تم استلامها" Width="100%">
                    <table align="right" class="style6" dir="rtl">
                        <tr>
                            <td>
                                <asp:GridView ID="GridView2" runat="server" 
                BorderColor="#999999" BorderStyle="None" BorderWidth="1px" CellPadding="3" 
                                                    GridLines="Vertical" AutoGenerateColumns="False">
               <AlternatingRowStyle BackColor="#DCDCDC" />
                                                    <Columns>
                                                        <asp:BoundField DataField="dat_hgz" HeaderText="تاريخ الحجز" />
                                                        <asp:BoundField DataField="qunt" HeaderText="الحمولة" />
                                                        <asp:BoundField DataField="ghrpt" HeaderText="الغراب" />
                                                        <asp:BoundField DataField="dat_endtw" HeaderText="تاريخ الإستلام" />
                                    </Columns>
                                                    <FooterStyle BackColor="#CCCCCC" ForeColor="Black" />
                                                    <HeaderStyle BackColor="#B0B0AF" Font-Bold="True" ForeColor="White" />
                                                    <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                                                    <RowStyle BackColor="#EEEEEE" ForeColor="Black" />
                                                    <SelectedRowStyle BackColor="#008A8C" Font-Bold="True" ForeColor="White" />
                                                    <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                                    <SortedAscendingHeaderStyle BackColor="#0000A9" />
                                                    <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                                    <SortedDescendingHeaderStyle BackColor="#000065" />
                </asp:GridView>
                                </td>
                        </tr>
                    </table>
                </asp:Panel>
            </td>
        </tr>
        <tr>
            <td>
                <img alt="" class="style4" src="img/down%20agreba.jpg" /></td>
        </tr>
    </table>
</asp:Content>
