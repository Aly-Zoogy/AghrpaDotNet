<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="morga.aspx.cs" Inherits="AGHRPA.gho2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
    .style3
    {
        width: 789px;
        float: right;
    }
        .style4
        {
            width: 100%;
            float: right;
        }
        .style5
        {
            text-align: center;
            font-size: large;
        }
         .style6
        {
            width: 789px;
            height: 25px;
        }
        .auto-style2 {
            width: 10%;
        }
        .auto-style3 {
            width: 30%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table align="center" class="style3" dir="rtl">
    <tr>
        <td>
            <asp:Panel ID="Panel1" runat="server" Width="100%">
                <table align="center" class="style4" dir="rtl">
                    <tr>
                        <td class="style5" bgcolor="#DFDFDF">
                            تــــقـــــــــاريـــــــر و إحــــصـــــــائـــيــــــــات</td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Panel ID="Panel2" runat="server" BackColor="#DFDFDF" 
                                GroupingText="خزينة الأهالي">
                                <table align="center" class="style4" dir="rtl">
                                    <tr>
                                        <td class="auto-style2" >
                                            اسم الموظف</td>
                                        <td class="auto-style3">
                                            <asp:DropDownList ID="DropDownList1" runat="server" 
                                                DataSourceID="SqlDataSource1" DataTextField="name" DataValueField="dep" 
                                                Width="128px">
                                            </asp:DropDownList>
                                            <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
                                                ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" 
                                                SelectCommand="SELECT [dep], [name] FROM [emp] ORDER BY [id]" 
                                                onselecting="SqlDataSource1_Selecting">
                                            </asp:SqlDataSource>
                                        </td>
                                       
                                        <td class="auto-style2">
                                            التاريخ</td>
                                        <td class="auto-style3">
                                            <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                                        </td>
                                        <td class="auto-style3">
                                            <asp:Button ID="Button1" runat="server" Text="طـبـاعــــة" onclick="Button1_Click" />
                                        </td>
                                   
                                     </tr>
                                </table>
                            </asp:Panel>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Panel ID="Panel3" runat="server" BackColor="#DFDFDF" 
                                GroupingText="خزينة الخاص">
                                <table align="center" class="style4" dir="rtl">
                                    <tr>
                                        <td class="auto-style2">
                                            اسم الموظف</td>
                                        <td class="auto-style3">
                                            <asp:DropDownList ID="DropDownList5" runat="server" 
                                                DataSourceID="SqlDataSource1" DataTextField="name" DataValueField="dep" 
                                                Width="128px">
                                            </asp:DropDownList>
                                            <asp:SqlDataSource ID="SqlDataSource3" runat="server" 
                                                ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" 
                                                SelectCommand="SELECT [dep], [name] FROM [emp] ORDER BY [id]" 
                                                onselecting="SqlDataSource1_Selecting">
                                            </asp:SqlDataSource>
                                        </td>
                                       
                                        <td class="auto-style2">
                                            التاريخ</td>
                                        <td class="auto-style3">
                                            <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox>
                                        </td>
                                        
                                       
                                        <td>
                                            <asp:Button ID="Button3" runat="server" Text="دفع نقدي" OnClick="Button3_Click"  />
                                        </td>
                                       
                                        
                                    </tr>
                                </table>
                                <table align="center" class="style4" dir="rtl">
                                    <tr>
                                        <td class="auto-style2">
                                            </td>
                                        <td class="auto-style3">
                                            
                                        </td>
                                       
                                        <td class="auto-style2">
                                            </td>
                                        <td class="auto-style3">
                                           
                                        </td>
                                        
                                       
                                        <td>
                                           <asp:Button ID="Button4" runat="server" Text="غير نقدي" OnClick="Button4_Click"  />
                                        </td>
                                       
                                    </tr>
                                </table>
                                <table align="center" class="style4" dir="rtl">
                                    <tr>
                                        <td class="auto-style2">
                                            </td>
                                        <td class="auto-style3">
                                            
                                        </td>
                                       
                                        <td class="auto-style2">
                                            </td>
                                        <td class="auto-style3">
                                           
                                        </td>
                                        
                                       
                                        <td>
                                           <asp:LinkButton ID="LinkButton4" runat="server" OnClick="LinkButton4_Click"  >حذف إيصال خاص</asp:LinkButton>
                                        </td>
                                       
                                    </tr>
                                </table>
                            </asp:Panel>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Panel ID="Panel5" runat="server" BackColor="#DFDFDF" 
                                GroupingText="الأغـــربـــة">
                                <table align="center" class="style4" dir="rtl">
                                    
                                    <tr>
                                        <td class="auto-style2">
                                            حـدد الغـراب</td>
                                        <td class="auto-style3">
                                            <asp:DropDownList ID="DropDownList2" runat="server" 
                                                datasourceid="SqlDataSource2" DataTextField="korn" DataValueField="id" 
                                                Width="128px">
                                            </asp:DropDownList>
                                            <asp:SqlDataSource ID="SqlDataSource2" runat="server" 
                                                ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" 
                                                SelectCommand="SELECT * FROM [kor] ORDER BY [id]"></asp:SqlDataSource>
                                        </td>
                                       
                                        <td class="auto-style2">
                                            التاريخ</td>
                                        <td class="auto-style3">
                                            <asp:TextBox ID="TextBox2"   runat="server"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:Button ID="Button2" runat="server" Text="طـبـاعــــة" onclick="Button2_Click" />
                                        </td>
                                         
                                    </tr>
                                </table>
                            </asp:Panel>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Panel ID="Panel4" runat="server" BackColor="#DFDFDF" 
                                GroupingText="احصائيات بيانية">
                                <table align="center" class="style4" dir="rtl">
                                    <tr>
                                        <td width="40%">
                                            <asp:LinkButton ID="LinkButton3" runat="server" onclick="LinkButton3_Click">عدد الجوابات المحجوزة خلال شهر</asp:LinkButton>
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="DropDownList6" runat="server">
                                                <asp:ListItem Value="1">يناير</asp:ListItem>
                                                <asp:ListItem Value="2">فبراير</asp:ListItem>
                                                <asp:ListItem Value="3">مارس</asp:ListItem>
                                                <asp:ListItem Value="4">ابريل</asp:ListItem>
                                                <asp:ListItem Value="5">مايو</asp:ListItem>
                                                <asp:ListItem Value="6">يونيو</asp:ListItem>
                                                <asp:ListItem Value="7">يوليو</asp:ListItem>
                                                <asp:ListItem Value="8">اغسطس</asp:ListItem>
                                                <asp:ListItem Value="9">سبتمبر</asp:ListItem>
                                                <asp:ListItem Value="10">اكتوبر</asp:ListItem>
                                                <asp:ListItem Value="11">فبراير</asp:ListItem>
                                                <asp:ListItem Value="12">ديسمبر</asp:ListItem>
                                                <asp:ListItem Selected="True" Value="0">اختر الشهر</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td>
                                            &nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td width="40%">
                                            <asp:LinkButton ID="LinkButton2" runat="server" onclick="LinkButton2_Click">عدد الجوابات المنصرفة خلال شهر</asp:LinkButton>
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="DropDownList4" runat="server">
                                                <asp:ListItem Value="1">يناير</asp:ListItem>
                                                <asp:ListItem Value="2">فبراير</asp:ListItem>
                                                <asp:ListItem Value="3">مارس</asp:ListItem>
                                                <asp:ListItem Value="4">ابريل</asp:ListItem>
                                                <asp:ListItem Value="5">مايو</asp:ListItem>
                                                <asp:ListItem Value="6">يونيو</asp:ListItem>
                                                <asp:ListItem Value="7">يوليو</asp:ListItem>
                                                <asp:ListItem Value="8">اغسطس</asp:ListItem>
                                                <asp:ListItem Value="9">سبتمبر</asp:ListItem>
                                                <asp:ListItem Value="10">اكتوبر</asp:ListItem>
                                                <asp:ListItem Value="11">فبراير</asp:ListItem>
                                                <asp:ListItem Value="12">ديسمبر</asp:ListItem>
                                                <asp:ListItem Selected="True" Value="0">اختر الشهر</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td>
                                            &nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td width="40%">
                                            <asp:LinkButton ID="LinkButton1" runat="server" onclick="LinkButton1_Click">كمية المياه المنصرفة خلال شهر</asp:LinkButton>
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="DropDownList3" runat="server">
                                                <asp:ListItem Value="1">يناير</asp:ListItem>
                                                <asp:ListItem Value="2">فبراير</asp:ListItem>
                                                <asp:ListItem Value="3">مارس</asp:ListItem>
                                                <asp:ListItem Value="4">ابريل</asp:ListItem>
                                                <asp:ListItem Value="5">مايو</asp:ListItem>
                                                <asp:ListItem Value="6">يونيو</asp:ListItem>
                                                <asp:ListItem Value="7">يوليو</asp:ListItem>
                                                <asp:ListItem Value="8">اغسطس</asp:ListItem>
                                                <asp:ListItem Value="9">سبتمبر</asp:ListItem>
                                                <asp:ListItem Value="10">اكتوبر</asp:ListItem>
                                                <asp:ListItem Value="11">فبراير</asp:ListItem>
                                                <asp:ListItem Value="12">ديسمبر</asp:ListItem>
                                                <asp:ListItem Selected="True" Value="0">اختر الشهر</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td>
                                            &nbsp;</td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <img alt="" class="style6" src="img/down%20agreba.jpg" /></td>
                    </tr>
                </table>
            </asp:Panel>
        </td>
    </tr>
</table>
</asp:Content>
