<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="mnafth3.aspx.cs" Inherits="AGHRPA.mnafth3" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .style3
        {
            width: 789px;
        }
        .style4
        {
            font-size: large;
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
    <table align="center" class="style3" dir="rtl">
        <tr>
            <td bgcolor="#DFDFDF" style="text-align: center">
                <span class="style5">مـــــــنـــــــــــافــــــــــــــــذ 
                التــــــــــــوزيـــــــــــــــــع</span>(نـظام الكارتات)</td>
        </tr>
       <tr>
                       
                       
       <td bgcolor="#DFDFDF" style="text-align: center">
           <table align="center" class="style6">
               <tr>
                   <td>
                       <asp:LinkButton ID="LinkButton1" runat="server" onclick="LinkButton1_Click1">مشترك جديد</asp:LinkButton>
                      
                       
                   </td>
                   <td>
                       
                     
                               <asp:LinkButton ID="LinkButton2" runat="server" onclick="LinkButton2_Click" CausesValidation="false">استعلام عن مشترك</asp:LinkButton>
                               
                          
                       
                   </td>
               </tr>
           </table>
           </td></tr>
        <tr>
            <td>
              
      
                
                
                <asp:MultiView ID="MultiView1" runat="server" ActiveViewIndex="0">
                   
                    <asp:View ID="View1" runat="server">
                        
                                <asp:Panel ID="Panel2" runat="server" BackColor="#DFDFDF">
                                    <table align="center" class="style3" dir="rtl">
                                        <tr>
                                            <td align="right" valign="bottom">
                                                استعلام عن عميل بــ</td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td align="right" colspan="2" width="20%">
                                                <asp:DropDownList ID="DropDownList5" runat="server" Width="107px" 
                                                    AutoPostBack="True" onselectedindexchanged="DropDownList5_SelectedIndexChanged">
                                                    <asp:ListItem>اسم العميل</asp:ListItem>
                                                    <asp:ListItem>متشابهات الاسم</asp:ListItem>
                                                    <asp:ListItem>رقم الكارتة</asp:ListItem>
                                                    <asp:ListItem>الرقم الألي</asp:ListItem>
                                                    <asp:ListItem>الرقم القومي</asp:ListItem>
                                                    <asp:ListItem>رقم شاسيه عداد الكهرباء</asp:ListItem>
                                                    <asp:ListItem></asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:DropDownList ID="DropDownList6" runat="server" Width="107px" 
                                                    Visible="false" onselectedindexchanged="DropDownList6_SelectedIndexChanged">
                                                    <asp:ListItem>يبدأ بـ</asp:ListItem>
                                                    <asp:ListItem>ينتهي بـ</asp:ListItem>
                                                    <asp:ListItem>يحتوي علي</asp:ListItem>
                                                     </asp:DropDownList>     
                                                <asp:TextBox ID="TextBox10" runat="server" style="font-size: large" 
                                                    Width="115px"></asp:TextBox>
                                                <asp:Button ID="Button2" runat="server" onclick="Button2_Click" 
                                                    Text="عـــــــــــــــرض" Width="93px" />
                                                <asp:Button ID="Button3" runat="server" Text="تـــــعــــــديـــــــل" 
                                                    Width="93px" onclick="Button3_Click" Visible="False" />
                                                <asp:Button ID="Button4" runat="server"  
                                                    Text="حـــــــــــــــذف" Width="93px" Visible="False" />
                                                <asp:Label ID="Label3" runat="server" Visible="False"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="right" colspan="2" valign="bottom">
                                                <asp:GridView ID="GridView1" runat="server" BackColor="White" 
                                                    BorderColor="#999999" BorderStyle="None" BorderWidth="1px" CellPadding="3" 
                                                    GridLines="Vertical" 
                                                    onselectedindexchanged="GridView1_SelectedIndexChanged" >
                                                    <AlternatingRowStyle BackColor="#DCDCDC" />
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
                                                <asp:SqlDataSource ID="SqlDataSource2" runat="server"></asp:SqlDataSource>
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                       
                    </asp:View>
                     
                    <asp:View ID="View2" runat="server">
                    <asp:Panel ID="Panel1" runat="server" BackColor="#DFDFDF">
    <table align="center" class="style3" dir="rtl">
        <tr>
            <td class="style4" width="25%">
                <asp:Label ID="Label4" runat="server" Text="الـرقم الألـي"></asp:Label>
            </td>
            <td colspan="2">
                
                        <asp:TextBox ID="TextBox11" runat="server" CssClass="style4" Height="30px" 
                            Width="128px" ReadOnly="True"></asp:TextBox>
                    
            </td>
        </tr>
        <tr>
            <td class="style4" width="25%">
                <asp:Label ID="Label2" runat="server" Text="رقم الكارتة"></asp:Label>
            </td>
            <td colspan="2">
                <asp:TextBox ID="TextBox1" runat="server" Height="30px" Enabled="False" 
                    CssClass="style4" Width="128px"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="style4" width="25%">
                اسم المواطن</td>
            <td colspan="2">
                <asp:TextBox ID="TextBox2" runat="server" Width="234px" Height="30px" 
                    CssClass="style4"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
                    ErrorMessage="ادخل اسم المواطن" ControlToValidate="TextBox2" 
                    ForeColor="Red"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td class="style4" width="25%">
                الرقم القومي</td>
            <td colspan="2">
                <asp:TextBox ID="TextBox3" runat="server" Width="234px" Height="30px" 
                    CssClass="style4"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" 
                    ErrorMessage="ادخل الرقم القومي" ControlToValidate="TextBox3" 
                    EnableViewState="False" ForeColor="Red"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td class="style4" width="25%">
                المنطقة</td>
            <td colspan="2">
               <asp:TextBox ID="TextBox12" runat="server" Height="30px" Visible="False" 
                    Width="234px"></asp:TextBox><br />
                <asp:DropDownList ID="DropDownList1" runat="server" Height="30px" Width="234px" 
                    DataSourceID="SqlDataSource1" DataTextField="plc" DataValueField="plc" 
                    CssClass="style4">
                </asp:DropDownList>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" 
                    ErrorMessage="ادخل المنطقة" ControlToValidate="DropDownList1" 
                    ForeColor="Red"></asp:RequiredFieldValidator>
                <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" 
                    SelectCommand="SELECT [plc] FROM [plac] ORDER BY [plc]"></asp:SqlDataSource>
                
            </td>
        </tr>
        <tr>
            <td class="style4" width="25%">
                العنوان</td>
            <td>
                <asp:TextBox ID="TextBox4" runat="server" Width="419px" Height="30px" 
                    CssClass="style4"></asp:TextBox>
            </td>
            <td width="25%">
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style4" width="25%">
                تليفون</td>
            <td>
                
                <asp:TextBox ID="TextBox5" runat="server" Height="30px" Width="128px" 
                    CssClass="style4"></asp:TextBox>
                <asp:TextBox ID="TextBox6" runat="server" Height="30px" CssClass="style4" 
                    Width="128px"></asp:TextBox>
                
            </td>
            <td width="25%">
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style4" width="25%">
                الحصة المقررة شهريا</td>
            <td>
                <asp:DropDownList ID="DropDownList2" runat="server" Height="30px" Width="128px" 
                    CssClass="style4">
                    <asp:ListItem Value="0">أدخل الحصة</asp:ListItem>
                    <asp:ListItem Value="4">4 طن</asp:ListItem>
                    <asp:ListItem Value="8">8 طن</asp:ListItem>
                    <asp:ListItem Value="10">10 طن</asp:ListItem>
                    <asp:ListItem Value="15">15 طن</asp:ListItem>
                    <asp:ListItem Value="20">20 طن</asp:ListItem>
                    <asp:ListItem Value="25">25 طن</asp:ListItem>
                    <asp:ListItem Value="30">30 طن</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td width="25%">
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style4" width="25%">
                عدد مرات صرف الحصة</td>
            <td>
                <asp:DropDownList ID="DropDownList3" runat="server" Height="30px" Width="128px" 
                    CssClass="style4">
                    <asp:ListItem Value="0">أدخل العدد</asp:ListItem>
                    <asp:ListItem>1</asp:ListItem>
                     <asp:ListItem>2</asp:ListItem>
                    <asp:ListItem>3</asp:ListItem>
                    <asp:ListItem>4</asp:ListItem>
                    <asp:ListItem>5</asp:ListItem>
                    <asp:ListItem>6</asp:ListItem>
                </asp:DropDownList>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" 
                    ControlToValidate="DropDownList3" ErrorMessage="ادخل عدد مرات صرف الحصة" 
                    ForeColor="Red"></asp:RequiredFieldValidator>
                </td>
            <td width="25%">
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style4" width="25%">
                تاريخ الإشتراك</td>
            <td>
                <asp:TextBox ID="TextBox7" runat="server" Height="30px" CssClass="style4" 
                    Width="128px"></asp:TextBox>
            </td>
            <td width="25%">
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style4" width="25%">
                رقم ايصال قيمة الكارتة</td>
            <td>
                <asp:TextBox ID="TextBox8" runat="server" Height="30px" Width="128px" 
                    CssClass="style4"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" 
                    ControlToValidate="TextBox8" ErrorMessage="ادخل رقم ايصال قيمة الكارتة" 
                    ForeColor="Red"></asp:RequiredFieldValidator>
            </td>
            <td width="25%">
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style4" width="25%">
                رقم شاسيه عداد الكهرباء</td>
            <td>
                <asp:TextBox ID="TextBox9" runat="server" Height="30px" CssClass="style4" 
                    Width="128px"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" 
                    ControlToValidate="TextBox9" ErrorMessage="ادخل رقم شاسيه عداد الكهرباء" 
                    ForeColor="Red"></asp:RequiredFieldValidator>
            </td>
            <td width="25%">
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style4" width="25%">
                حالة العميل</td>
            <td>
                <asp:DropDownList ID="DropDownList4" runat="server" Height="30px" Width="128px" 
                    CssClass="style4">
                    <asp:ListItem Value="حدد الحالة">حدد الحالة</asp:ListItem>
                    <asp:ListItem Value="ساري">ساري</asp:ListItem>
                    <asp:ListItem Value="غير ساري">غير ساري</asp:ListItem>
                    <asp:ListItem></asp:ListItem>
                </asp:DropDownList>
            </td>
            <td width="25%">
                &nbsp;</td>
        </tr>
        <tr>
        <td width="25%">
                <asp:CheckBox ID="CheckBox1" runat="server" Text="سماح مؤقت" />
            </td>
            <td>
                <asp:Button ID="Button1" runat="server" 
                    Text="إضـافـة عـمـيـل" Width="90px" onclick="Button1_Click1" 
                    Height="30px" />
                <asp:Button ID="Button5" runat="server" Height="30px" 
                    Text="تــــعـــــديــــــل" Width="90px" onclick="Button5_Click" />
                &nbsp;&nbsp;
                <asp:Label ID="Label5" runat="server" Text="عدد الكرتات السارية"></asp:Label>
                &nbsp;
                <asp:Label ID="Label1" runat="server"></asp:Label>
            </td>
            <td width="25%">
                &nbsp;</td>
        </tr>
            
        
        
    </table>
    </asp:Panel>
                    </asp:View>
                </asp:MultiView>
          
                
                
                </td>
        </tr>
       
        <tr>
            <td>
               
                                    <img alt="" class="style7" src="img/down%20agreba.jpg" /></td>
        </tr>
    </table>
   
</asp:Content>
