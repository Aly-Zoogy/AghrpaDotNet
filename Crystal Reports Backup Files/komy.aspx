<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="komy.aspx.cs" Inherits="AGHRPA.komy" %>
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
        .auto-style1 {
            font-weight: bold;
        }
    .auto-style2 {
        width: 297px;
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
                        style="font-size: x-large"></asp:Label>
                </td>
        </tr>
        <tr>
            <td align="center" bgcolor="#DFDFDF">
                    <table class="style6">
                        <tr>
                            <td><strong>
                                <asp:Button ID="Button7" runat="server" BackColor="#3399FF" CssClass="auto-style1" ForeColor="White" Height="50px" OnClick="Button7_Click" Text="حجز كارته" Width="200px" />
                                </strong></td>
                            <td><strong>
                                <asp:Button ID="Button9" runat="server" BackColor="#3399FF" CssClass="auto-style1" ForeColor="White" Height="50px" Text="حجز رقم قومى" Width="200px" OnClick="Button9_Click" />
                                </strong></td>
                            <td><strong>
                                <asp:Button ID="Button8" runat="server" BackColor="#3399FF" ForeColor="White" Height="50px" OnClick="Button8_Click" Text="حجز أشتراك" Width="200px" />
                                </strong></td>
                        </tr>
                    </table>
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
                            أدخل الرقم القومى</td>
                        <td>
                            <asp:TextBox ID="TextBox9" runat="server" Height="30px" OnTextChanged="TextBox9_TextChanged"></asp:TextBox>
                            <asp:Button ID="Button2" runat="server" Text="عرض بالرقم القومى" Height="30px" 
                                onclick="Button2_Click" ValidationGroup="g2" />
                        </td>
                        <TD>

                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" 
                                ErrorMessage="رقم قومى غير صحيح" ForeColor="#CC0000" 
                                ValidationExpression="\d{14}" ValidationGroup="g2" 
                                ControlToValidate="TextBox9"></asp:RegularExpressionValidator>

                        </TD>
                       
                    </tr>
                     <tr>
                        <td>
                            أدخل رقم المحمول</td>
                        <td>
                            <asp:TextBox ID="txtphon" runat="server" Height="30px"></asp:TextBox>
                            <asp:Button ID="Button3" runat="server" Text="عرض بالرقمين معا" Height="30px" 
                                 ValidationGroup="gbtn3" OnClick="Button3_Click" />
                        </td>
                        <TD>

                            <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" 
                                ErrorMessage="رقم محمول غير صحيح" ForeColor="#CC0000" 
                                ValidationExpression="\d{11}" ValidationGroup="gbtn3" 
                                ControlToValidate="txtphon"></asp:RegularExpressionValidator>

                        </TD>
                       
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
                            <td class="auto-style2">
                                <asp:TextBox ID="TextBox10" runat="server" Height="30px" Width="214px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
                                    ControlToValidate="TextBox10" ErrorMessage="ادخل الاسم" ForeColor="#CC0000" 
                                    ValidationGroup="g1"></asp:RequiredFieldValidator>
                            </td>
                            <td>
                                &nbsp;</td>
                            <td>
                            <asp:TextBox ID="TextBox1" runat="server" Height="30px" Width="200px" 
                                    Visible="False"></asp:TextBox>
                                <asp:DropDownList ID="DropDownList2" runat="server" AppendDataBoundItems="True" 
                                    DataSourceID="SqlDataSource1" DataTextField="plc" DataValueField="plc" 
                                    Height="30px" Width="200px" Visible="False">
                                </asp:DropDownList>
                                <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" 
                                    SelectCommand="SELECT [id], [plc] FROM [plac] ORDER BY [id]">
                                </asp:SqlDataSource>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                العنوان</td>
                            <td colspan="3">
                                <asp:TextBox ID="TextBox11" runat="server" Height="30px" Width="584px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" 
                                    ControlToValidate="TextBox11" ErrorMessage="ادخل العنوان" ForeColor="#CC0000" 
                                    ValidationGroup="g1"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                محمول</td>
                            <td class="auto-style2">
                                <asp:TextBox ID="TextBox12" runat="server" Height="30px" Width="200px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" 
                                    ControlToValidate="TextBox12" ErrorMessage="ادخل رقم تليفون" 
                                    ForeColor="#CC0000" ValidationGroup="g1"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="TextBox12" ErrorMessage="رقم الهاتف غير صحيح" ForeColor="Red" ValidationExpression="^[a-zA-Z0-9'@&amp;#.\s]{11}$"></asp:RegularExpressionValidator>
                            </td>
                            <td>
                                مــنـــزل</td>
                            <td>
                                <asp:TextBox ID="TextBox13" runat="server" Height="30px" Width="200px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                      <!--      <td>
                                سماحية الصرف</td>
                            <td class="auto-style2">
                                <asp:DropDownList ID="DropDownList1" runat="server" Height="30px" Width="200px">
                                    <asp:ListItem>حدد الصلاحية</asp:ListItem>
                                    <asp:ListItem>مسموح</asp:ListItem>
                                    <asp:ListItem>غير مسموح</asp:ListItem>
                                </asp:DropDownList>
                                &nbsp;</td>-->
                            <td>
                                المسافة</td>
                            <td>
                                <asp:TextBox ID="TextBox16" runat="server" Height="30px" TextMode="Number" Width="200px" Enabled="False">10</asp:TextBox>
                               <!-- <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" 
                                    ControlToValidate="TextBox16" ErrorMessage="ادخل المسافه" ForeColor="#CC0000" 
                                    ValidationGroup="g1"></asp:RequiredFieldValidator>-->
                            </td>
                        </tr>
                        <tr>
                            <td>حالة الصرف</td>
                            <td class="auto-style2">
                                <asp:RadioButtonList ID="RadioButtonList1" runat="server" RepeatDirection="Horizontal" Enabled="False">
                                    <asp:ListItem>متصل</asp:ListItem>
                                    <asp:ListItem>غير متصل</asp:ListItem>
                                </asp:RadioButtonList>
                            </td>
                            <td>الحموله</td>
                            <td>
                                <asp:TextBox ID="TextBox15" runat="server" Height="30px" TextMode="Number" Width="200px">10</asp:TextBox>
                                <span class="style7">طن</span>&nbsp;</td>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidatorT15" runat="server" 
                                    ControlToValidate="TextBox15" ErrorMessage="ادخل الحموله" ForeColor="#CC0000" 
                                    ValidationGroup="g1"></asp:RequiredFieldValidator>
                        </tr>
                        <tr>
                            <td>الغراب</td>
                            <td class="auto-style2">
                                <asp:DropDownList ID="DropDownList3" runat="server" AppendDataBoundItems="True" CausesValidation="True" DataSourceID="SqlDataSource2" DataTextField="korn" DataValueField="id" Height="30px" Width="200px">
                                </asp:DropDownList>
                            </td>
                            <td>&nbsp;</td>
                            <td>
                                <asp:SqlDataSource ID="SqlDataSource2" runat="server" ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" SelectCommand="SELECT [id], [korn] FROM [kor] ORDER BY [id]"></asp:SqlDataSource>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;</td>
                            <td class="auto-style2">
                                <asp:Label ID="Label12" runat="server" Font-Size="X-Large" ForeColor="#CC0000" 
                                    Text="Label" Visible="False"></asp:Label>
                            </td>
                            <td>
                                &nbsp;</td>
                            <td align="center">
                                <asp:Button ID="Button1" runat="server" Text="سماح بالحجز" 
                                    onclick="Button1_Click" Enabled="False" ValidationGroup="g1" />
                                <asp:Button ID="Button10" runat="server"   Text="تحديث بيانات" ValidationGroup="g1" OnClick="Button10_Click" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </td>
        </tr>
        <tr>
            <td style="text-align: right">
                <asp:Panel ID="Panel3" runat="server" BackColor="#DFDFDF" 
                    GroupingText="جـوابات تم حجزها" Width="100%">
                    <table align="right" class="style6" dir="rtl">
                        <tr>
                            <td>
                                <asp:GridView ID="GridView1" runat="server" 
                BorderColor="#999999" BorderStyle="None" BorderWidth="1px" CellPadding="3" 
                                                    GridLines="Vertical" AutoGenerateColumns="False">
               <AlternatingRowStyle BackColor="#DCDCDC" />
                                                    <Columns>
                                                      <asp:BoundField DataField="adrs" HeaderText="العنوان" />
                                                          <asp:BoundField DataField="dat_hgz" HeaderText="تاريخ الحجز" />
                                                        <asp:BoundField DataField="qunt" HeaderText="الحمولة" />
                                                        <asp:BoundField DataField="ghrpt" HeaderText="الغراب" />
                                                        <asp:BoundField DataField="kind" HeaderText="نوع الحجز" />
                                                        <asp:BoundField DataField="num" HeaderText="الرقم" />
                                                        <asp:BoundField DataField="phon" HeaderText="رقم محمول" />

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
                                                        <asp:BoundField DataField="adrs" HeaderText="العنوان" />
                                                        <asp:BoundField DataField="dat_hgz" HeaderText="تاريخ الحجز" />
                                                        <asp:BoundField DataField="qunt" HeaderText="الحمولة" />
                                                        <asp:BoundField DataField="ghrpt" HeaderText="الغراب" />
                                                        <asp:BoundField DataField="dat_endtw" HeaderText="تاريخ الإستلام" />
                                                         <asp:BoundField DataField="kind" HeaderText="نوع الحجز" />
                                                        <asp:BoundField DataField="num" HeaderText="الرقم" />
                                                        <asp:BoundField DataField="phon" HeaderText="رقم محمول" />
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
