<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="custmerslist.aspx.cs" Inherits="AGHRPA.custmerslist" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .style3
        {
            width: 768px;
        }
        .style4
        {
            text-align: center;
        }
        .style5
        {
            font-size: x-large;
        }
        .style6
        {
            width: 100%;
           
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
   
    <table class="style3" >
      <tr bgcolor="#DFDFDF">
       
      <td   align="center" colspan="2">
      <table width="100%"><tr><td width="5%" align="left" >
          <asp:ImageButton ID="ImageButton1" runat="server"  PostBackUrl="~/morghorap.aspx" ImageUrl="~/img/2.jpg" Width="50" Height="50" />
                       
                  <td width="42.5%" align="center">
                    <asp:DropDownList ID="DropDownList2" runat="server" AutoPostBack="True" 
                    DataSourceID="SqlDataSource4" DataTextField="korn" DataValueField="id" 
                    Height="30px" onselectedindexchanged="DropDownList2_SelectedIndexChanged" 
                    Width="150px" style="text-align: center" AppendDataBoundItems="True">
                </asp:DropDownList>
                <asp:SqlDataSource ID="SqlDataSource4" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" 
                    SelectCommand="SELECT [id],[korn] FROM [kor] ORDER BY [id]">
                </asp:SqlDataSource>
                    <span class="style5">غـــراب</span></td>
          <td width="42.5%" align="center">
                    <asp:DropDownList ID="DropDownList3" runat="server" Height="30px" Width="150px" CausesValidation="True" AutoPostBack="True" OnSelectedIndexChanged="DropDownList3_SelectedIndexChanged">
                                    <asp:ListItem Value="4">4</asp:ListItem>
                                    <asp:ListItem Value="8">8</asp:ListItem>
                                    <asp:ListItem Value="10">10</asp:ListItem>
                                    <asp:ListItem Value="15">15</asp:ListItem>
                                    <asp:ListItem Value="20">20</asp:ListItem>
                                    <asp:ListItem Value="25">25</asp:ListItem>
                                    <asp:ListItem Value="30">30</asp:ListItem>
                                </asp:DropDownList>
                    <span class="style5">حمولة</span>
                </td> 
                   </tr></table></td>
                    </tr>
        <tr>
            <td bgcolor="#DFDFDF" align="right">
            <table><tr>
            
            <td>
             <asp:DropDownList ID="DropDownList1" runat="server" 
                    DataSourceID="SqlDataSource3" DataTextField="nam" DataValueField="nam" 
                    Height="30px" Width="260px" CssClass="style6" 
                    onselectedindexchanged="DropDownList1_SelectedIndexChanged" AutoPostBack="true">
                </asp:DropDownList>
                <asp:SqlDataSource ID="SqlDataSource3" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" 
                    SelectCommand="SELECT [nam] FROM [drivr] ORDER BY [nam]">
                </asp:SqlDataSource>
            </td><td>اسم السائق</td>
            <td>
                <asp:TextBox ID="TextBox8" runat="server" Height="30px"></asp:TextBox></td>
                <td>تاريخ</td>
            <td ></td>
                </tr></table>
                
                
            </td>
            <td bgcolor="#DFDFDF">
                
                <asp:DropDownList ID="DropDownList11" runat="server" Width="100px" 
                    AutoPostBack="True" 
                    onselectedindexchanged="DropDownList11_SelectedIndexChanged" 
                    DataSourceID="SqlDataSource6" DataTextField="plc" DataValueField="id">
                </asp:DropDownList>
                <asp:SqlDataSource ID="SqlDataSource6" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" 
                    SelectCommand="SELECT [id], [plc] FROM [plac] ORDER BY [id]">
                </asp:SqlDataSource>
منطقة
            </td>
        </tr>
        <tr>
            <td valign="top" bgcolor="#DFDFDF">

              
                    <table align="center" width="628px">
                        <tr>
                            <td class="style4">
                                تاريخ الحجز</td>
                            <td class="style4">
                                تليفون2</td>
                            <td class="style4">
                                تليفون1</td>
                            <td class="style4">
                                العنوان</td>
                            <td class="style4">
                                المنطقة</td>
                            <td class="style4">
                                الاسم</td>
                            <td class="style4">
                                رقم الإيصال</td>
                        </tr>
                        <tr>
                            <td>
                                <asp:TextBox ID="TextBox11" runat="server" Width="90px" Height="30px" 
                                    style="text-align: right"></asp:TextBox></td>
                            <td class="style4">
                                <asp:TextBox ID="TextBox6" runat="server" Width="90px" Height="30px" 
                                    style="text-align: right"></asp:TextBox>
                            </td>
                            <td class="style4">
                                <asp:TextBox ID="TextBox5" runat="server" Width="90px" Height="30px" 
                                    style="text-align: right"></asp:TextBox>
                            </td>
                            <td>
                                <asp:TextBox ID="TextBox4" runat="server" Height="30px" 
                                    style="text-align: right"></asp:TextBox>
                            </td>
                            <td>
                                <asp:TextBox ID="TextBox3" runat="server" Width="100px" Height="30px" 
                                    style="text-align: right"></asp:TextBox>
                            </td>
                            <td>
                                <asp:TextBox ID="TextBox2" runat="server" Width="120px" Height="30px" 
                                    style="text-align: right"></asp:TextBox>
                            </td>
                            <td>
                                <asp:TextBox ID="TextBox1" runat="server" Width="50px" Height="30px" 
                                    style="text-align: center"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                         <td>
                                <asp:Button ID="Button5" runat="server" Text="عودة" Width="95px" onclick="Button5_Click" 
                                    />
                            </td>
                            <td>
                                <asp:Button ID="Button4" runat="server" Text="قائمة انتظار" 
                                    onclick="Button4_Click" Width="95px" /></td>
                            <td>
                                <asp:Button ID="Button1" runat="server" Text="إضــافــة" Width="95px" 
                                    onclick="Button1_Click" />
                            </td>
                           
                            <td colspan="4" align="right">
                                <asp:TextBox ID="TextBox7" runat="server" Width="350px" Height="30px" 
                                    style="text-align: right"></asp:TextBox>
                                تسجيل ملاحظة</td>
                        </tr>
                        <tr>
                            <td colspan="7">
                                <asp:Panel ID="Panel3" runat="server" GroupingText="بيان بكشف السائق" 
                                    Direction="RightToLeft" Width="100%">
                                    <asp:GridView ID="GridView1" runat="server" 
                BorderColor="#999999" BorderStyle="None" BorderWidth="1px" CellPadding="3" 
                                                    GridLines="Vertical" AutoGenerateColumns="False">
               <AlternatingRowStyle BackColor="#DCDCDC" />
                                                    <Columns>
                                                        <asp:BoundField DataField="id" HeaderText="رقم الإيصال" />
                                                        <asp:BoundField DataField="nam" HeaderText="الاســــــم" />
                                                        <asp:BoundField DataField="plac" HeaderText="المنطقة" />
                                                        <asp:BoundField DataField="adrs" HeaderText="العـنـــــــوان" />
                                                        <asp:BoundField DataField="phon" HeaderText="محـمــول" />
                                                        <asp:BoundField DataField="phon2" HeaderText="مـنـزل" />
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
                                </asp:Panel>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="7" align="right">
                            
                                <table align="right" class="style6">
                                    <tr>
                                        <td>
                                            <asp:Button ID="Button2" runat="server" Text="طـبــاعـــــة" 
                                                onclick="Button2_Click" />
                                        </td>
                                        <td>
                                            &nbsp;</td>
                                        <td>
                                            &nbsp;</td>
                                        <td>
                                            &nbsp;</td>
                                        <td>
                                            &nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Button ID="Button3" runat="server" Text="طـبــاعـــــة" 
                                                onclick="Button3_Click" />
                                        </td>
                                        <td align="right" class="style4">
                                            <asp:TextBox ID="TextBox10" runat="server" Height="30px" Width="80px" 
                                                style="text-align: center" TabIndex="1"></asp:TextBox>
                                        </td>
                                        <td>
                                            عدد الايصالات
                                        </td>
                                        <td align="right" class="style4">
                                            <asp:TextBox ID="TextBox9" runat="server" Height="30px" Width="80px" 
                                                style="text-align: center"></asp:TextBox>
                                        </td>
                                        <td>
                                            طباعة كشف من ايصال رقم</td>
                                    </tr>
                                </table>
                            
                            </td></tr>
                    </table>
               

            </td>
            <td align="right" width="140px">
                <asp:Panel ID="Panel1" runat="server" BackColor="#DFDFDF" Height="615px" 
                    style="margin-left: 0px; font-weight: 700;" Width="137px">
                    <asp:ScriptManager ID="ScriptManager1" runat="server">
                    </asp:ScriptManager>
                    <table align="center" class="style12">
                        <tr>
                            <td align="center" class="style23">
                                <asp:Timer ID="Timer1" runat="server" ontick="Timer1_Tick">
                                </asp:Timer>
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>
                                        <asp:Label ID="Label10" runat="server" Text="Label" ></asp:Label>
                                        <asp:Label ID="Label8" runat="server" Text="إيـصـالات جـديـدة"></asp:Label>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" width="140px">
                                <asp:ListBox ID="ListBox1" runat="server" AutoPostBack="True" 
                                    DataSourceID="SqlDataSource1" DataTextField="id" DataValueField="id" 
                                    EnableViewState="False" Height="294px" 
                                    onselectedindexchanged="ListBox1_SelectedIndexChanged" style="margin-top: 0px" 
                                    Width="130px"></asp:ListBox>
                                <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" 
                                    SelectCommand="SELECT [id] FROM [koraptmp] WHERE (isnull(DATEDIFF(DAY, dat_hgz, GETDATE()),0)<(select num from show_gt where id=1)) AND (([flg] = @flg) AND ([ghrp] = @ghrp) AND ([qunt] = @qunt) AND ([nots] is null)) ORDER BY [id]">
                                    <SelectParameters>
                                        <asp:Parameter DefaultValue="0" Name="flg" Type="Int32" />
                                        <asp:ControlParameter ControlID="DropDownList2" Name="ghrp" 
                                            PropertyName="SelectedValue" Type="String" />
                                    <asp:ControlParameter ControlID="DropDownList3" Name="qunt" 
                                            PropertyName="SelectedValue" Type="String" />
                                    </SelectParameters>
                                    
                                   
                                </asp:SqlDataSource>
                                <asp:ListBox ID="ListBox2" runat="server" AutoPostBack="True"  Visible="false"
                                    DataSourceID="SqlDataSource2" DataTextField="id" DataValueField="id" 
                                    EnableViewState="False" Height="294px" 
                                    onselectedindexchanged="ListBox2_SelectedIndexChanged" style="margin-top: 0px" 
                                    Width="130px"></asp:ListBox>
                                <asp:SqlDataSource ID="SqlDataSource2" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" 
                                    SelectCommand="SELECT [id] FROM [koraptmp] WHERE (isnull(DATEDIFF(DAY, dat_hgz, GETDATE()),0)<(select num from show_gt where id=1)) AND (([flg] =0 or flg=2) AND ([ghrp] = @ghrp) AND ([qunt] = @qunt) AND ([nots] is null) AND ([plac] = @plac)) ORDER BY [id]">
                                   
                                    <SelectParameters>
                                       
                                        <asp:ControlParameter ControlID="DropDownList2" Name="ghrp" 
                                            PropertyName="SelectedValue" Type="String" />
                                            <asp:ControlParameter ControlID="DropDownList11" Name="plac" 
                                            PropertyName="SelectedItem.Text" Type="String" />
                                        <asp:ControlParameter ControlID="DropDownList3" Name="qunt" 
                                            PropertyName="SelectedValue" Type="String" />
                                    </SelectParameters>
                                </asp:SqlDataSource>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" valign="top">
                                <asp:Label ID="Label26" runat="server" ></asp:Label>
                                &nbsp;&nbsp;&nbsp;<asp:Label ID="Label19" runat="server" Text="إيـصـالات قيد الإنتظار"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top">
                                <asp:ListBox ID="ListBox3" runat="server" AutoPostBack="True" 
                                    DataSourceID="SqlDataSource5" DataTextField="id" DataValueField="id" 
                                    EnableViewState="False" Height="234px" 
                                    onselectedindexchanged="ListBox3_SelectedIndexChanged" style="margin-top: 0px" 
                                    Width="130px"></asp:ListBox>
                                <asp:SqlDataSource ID="SqlDataSource5" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" 
                                    SelectCommand="SELECT [id] FROM [koraptmp] WHERE (isnull(DATEDIFF(DAY, dat_hgz, GETDATE()),0)&lt;(select num from show_gt where id=1)) AND (([flg] = @flg) AND ([ghrp] = @ghrp) AND ([qunt] = @qunt) 
AND dat_tw is null) ORDER BY [id]">
                                    <SelectParameters>
                                        <asp:Parameter DefaultValue="2" Name="flg" Type="Int32" />
                                        <asp:ControlParameter ControlID="DropDownList2" Name="ghrp" 
                                            PropertyName="SelectedValue" Type="String" />
                                        <asp:ControlParameter ControlID="DropDownList3" Name="qunt" 
                                            PropertyName="SelectedValue" Type="String" />
                                    </SelectParameters>
                                </asp:SqlDataSource>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </td>
        </tr>
        <tr>
            <td valign="top">
              
            </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
    </table>
   
</asp:Content>
