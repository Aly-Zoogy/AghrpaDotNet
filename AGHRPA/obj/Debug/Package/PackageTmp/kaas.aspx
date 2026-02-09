<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="kaas.aspx.cs" Inherits="AGHRPA.kaas" %>

<%@ Register Assembly="DevExpress.Web.v19.1, Version=19.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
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
        .auto-style1 {
        font-size: large;
        height: 40px;
    }
    .auto-style2 {
        height: 40px;
    }
        .auto-style3 {
            font-size: large;
            height: 44px;
        }
        </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table align="center" class="style3" dir="rtl">
        <tr>
            <td bgcolor="#DFDFDF" style="text-align: center">
                <span class="style5">مـــــــنـــــــــــافــــــــــــــــذ 
                التــــــــــــوزيـــــــــــــــــع</span>(نـظام الخاص)</td>
        </tr>
       <tr>
                       
                       
       <td bgcolor="#DFDFDF" style="text-align: center">
           <table align="center" class="style6">
               <tr>
                   <td>
                       <asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click" >مشترك جديد</asp:LinkButton>
                      
                       
                   </td>
                   <td>
                       
                     
                               <asp:LinkButton ID="LinkButton2" runat="server"  CausesValidation="false" OnClick="LinkButton2_Click">استعلام عن مشترك</asp:LinkButton>
                               
                          
                       
                   </td>
                   <td>
                       <asp:LinkButton ID="LinkButton3" runat="server" OnClick="LinkButton3_Click"  >حجز مياه</asp:LinkButton>
                      
                       
                   </td>
                   <td>
                       <asp:LinkButton ID="LinkButton8" runat="server" OnClick="LinkButton8_Click"  >حجوزات الخاص</asp:LinkButton>
                      
                       
                   </td>
                   <td>
                       <asp:LinkButton ID="LinkButton5" runat="server" OnClick="LinkButton5_Click"    >بونات تحت الصرف</asp:LinkButton>
                      
                       
                   </td>
                   <td>
                       <asp:LinkButton ID="LinkButton4" runat="server" OnClick="LinkButton4_Click"   >بيان بمنصرف الخاص</asp:LinkButton>
                      
                       
                   </td>
                   <td>
                       <asp:LinkButton ID="LinkButton6" runat="server" OnClick="LinkButton6_Click"     >بيان بحجوزات الأهالي</asp:LinkButton>
                      
                       
                   </td>
                   <td>
                       <asp:LinkButton ID="LinkButton7" runat="server" OnClick="LinkButton7_Click" Visible="true"    >بيان بمنصرف الأهالي يومي</asp:LinkButton>
                      
                       
                   </td>
                      <td>
                       <asp:LinkButton ID="LinkButton9" runat="server" OnClick="LinkButton9_Click" Visible="true"    >بيان بمنصرف الأهالي</asp:LinkButton>
                      
                       
                   </td>
                   <td>
                       <asp:LinkButton ID="LinkButton10" runat="server"  Visible="true" OnClick="LinkButton10_Click"    >مراجعة أهالي</asp:LinkButton>
                      
                       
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
                                       <tr><td colspan="2" align="center" class="auto-style1" bgcolor="#DFDFDF">إستعلام عن عميل</td></tr></table>
                                        <table align="center" class="style3" dir="rtl">
                                        
                                        
                                        <tr>
                                            <td align="right" colspan="2" valign="bottom">
                                               
                                                <dx:ASPxGridView ID="ASPxGridView2" runat="server" AutoGenerateColumns="False" DataSourceID="SqlDataSource4" KeyFieldName="id" Theme="Office2010Silver" Caption="بيان بعملاء الخاص" Width="100%">
                                                    
                                                    <settingspager alwaysshowpager="True">
                                                    </settingspager>
                                                    <Settings ShowFilterRow="True" ShowGroupPanel="True" ShowFilterBar="Visible" ShowFilterRowMenu="True" ShowFooter="True"  />
                                                    <settingspopup>
                                                    <headerfilter minheight="140px">
                                                    </headerfilter>
                                                    </settingspopup>
                                                    <SettingsSearchPanel Visible="True" />
                                                    <editformlayoutproperties>
                                                    <settingsitemcaptions horizontalalign="Center" />
                                                    <settingsitemhelptexts horizontalalign="Center" />
                                                    </editformlayoutproperties>
                                                    <Columns>
                                                        <dx:GridViewDataTextColumn Caption="كود العميل" FieldName="id" ReadOnly="True" VisibleIndex="0"><HeaderStyle HorizontalAlign="Center" /><cellstyle horizontalalign="Center"></cellstyle></dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn Caption="الاسم" FieldName="nam" VisibleIndex="1"><HeaderStyle HorizontalAlign="Center" /><cellstyle horizontalalign="Center"></cellstyle></dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn Caption="العنوان" FieldName="adrs" VisibleIndex="2"><HeaderStyle HorizontalAlign="Center" /><cellstyle horizontalalign="Center"></cellstyle></dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn Caption="الفئة" FieldName="CatId" VisibleIndex="3"><HeaderStyle HorizontalAlign="Center" /><cellstyle horizontalalign="Center"></cellstyle></dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn Caption="النشاط" FieldName="SecId" VisibleIndex="4"><HeaderStyle HorizontalAlign="Center" /><cellstyle horizontalalign="Center"></cellstyle></dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn Caption="الكردون" FieldName="krdon" VisibleIndex="5"><HeaderStyle HorizontalAlign="Center" /><cellstyle horizontalalign="Center"></cellstyle></dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn Caption="المسافة" FieldName="dstnc" VisibleIndex="6"><HeaderStyle HorizontalAlign="Center" /><cellstyle horizontalalign="Center"></cellstyle></dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn Caption="الصرف" FieldName="srf" VisibleIndex="7"><HeaderStyle HorizontalAlign="Center" /><cellstyle horizontalalign="Center"></cellstyle></dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn Caption="الرصيد" FieldName="blnc" VisibleIndex="8"><HeaderStyle HorizontalAlign="Center" /><cellstyle horizontalalign="Center"></cellstyle></dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn Caption="تليفون" FieldName="phon" VisibleIndex="9"><HeaderStyle HorizontalAlign="Center" /><cellstyle horizontalalign="Center"></cellstyle></dx:GridViewDataTextColumn>
                                                    </Columns>
                                                    <totalsummary>
                                                    <dx:ASPxSummaryItem FieldName="blnc" ShowInGroupFooterColumn="اجمالي الأرصدة" SummaryType="Sum" />
                                                    <dx:ASPxSummaryItem FieldName="id" ShowInGroupFooterColumn="عدد العملاء" SummaryType="Count" />
                                                    </totalsummary>
                                                </dx:ASPxGridView>
                                                 <dx:ASPxGridViewExporter ID="ASPxGridViewExporter1" runat="server" ReportHeader="{\rtf1\fbidis\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset178 Times New Roman;}{\f1\fnil\fcharset0 Times New Roman;}}
\viewkind4\uc1\pard\ltrpar\qr\lang3073\f0\rtlch\fs20\'c7\'e1\'d4\'d1\'df\'c9 \'c7\'e1\'de\'c7\'c8\'d6\'c9 \'e1\'e3\'ed\'c7\'e5 \'c7\'e1\'d4\'d1\'c8 \'e6 \'c7\'e1\'d5\'d1\'dd \'c7\'e1\'d5\'cd\'ed\lang1033\f1\ltrch\par
\lang3073\f0\rtlch\'d4\'d1\'df\'c9 \'e3\'ed\'c7\'e5 \'c7\'e1\'d4\'d1\'c8 \'e6 \'c7\'e1\'d5\'d1\'dd \'c7\'e1\'d5\'cd\'ed \'c8\'e3\'d8\'d1\'e6\'cd\par
\'c5\'cf\'c7\'d1\'c9 \'c7\'e1\'e3\'e4\'c7\'dd\'d0\par
\pard\ltrpar\lang1033\f1\ltrch\par
}
" RightToLeft="True">
                                                </dx:ASPxGridViewExporter>
                                                 <asp:SqlDataSource ID="SqlDataSource4" runat="server" ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" SelectCommand="SELECT [id],[nam],[adrs],[CatId],[SecId],[krdon],[dstnc],[srf],[blnc],[phon] FROM [qaas] order by [id]"></asp:SqlDataSource>
                                            </td>
                                        </tr>
                                            <tr><td colspan="2" align="right">
                                                <asp:Button ID="Button2" runat="server" Text="طباعة" OnClick="Button2_Click" /></td></tr>
                                    </table>
                                </asp:Panel>
                       
                    </asp:View>
                     
                    <asp:View ID="View2" runat="server">
                    <asp:Panel ID="Panel1" runat="server" BackColor="#DFDFDF">
    <table align="center" class="style3" dir="rtl">
        <tr><td colspan="3" align="center" class="auto-style1" bgcolor="#DFDFDF">إضافة عميل جديد</td></tr>
        <tr>
            <td class="style4" width="25%">
                <asp:Label ID="Label2" runat="server" Text="استعلام عن عميل"></asp:Label>
            </td>
            <td colspan="2">
                
                        <asp:TextBox ID="txtfinid" runat="server" CssClass="style4" Height="30px" 
                            Width="128px" ></asp:TextBox>
                   
                        <asp:Button ID="Button3" runat="server"  ValidationGroup="g2" Height="32px" Text="..." OnClick="Button3_Click"  />
                 <asp:RequiredFieldValidator ID="RequiredFieldValidatorid" runat="server" ControlToValidate="txtfinid" ErrorMessage="ادخل كود العميل" ForeColor="Red" ValidationGroup="g2"></asp:RequiredFieldValidator>
                    
            </td>
        </tr>
         <tr>
            <td class="style4" width="25%">
                <asp:Label ID="Label4" runat="server" Text="كود العميل"></asp:Label>
            </td>
            <td colspan="2">
                
                        <asp:TextBox ID="txtid" runat="server" CssClass="style4" Height="30px" 
                            Width="128px" ReadOnly="True"></asp:TextBox>
                    
                     
                    
            </td>
        </tr>
        <tr>
            <td class="style4" width="25%">
                الاســــــم</td>
            <td colspan="2">
                <asp:TextBox ID="txtname" runat="server" Height="30px" Enabled="False" 
                    CssClass="style4" Width="230px"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ControlToValidate="txtname" ErrorMessage="ادخل الاسم" ForeColor="Red" ValidationGroup="g1"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td class="style4" width="25%">
                الـعـنــوان</td>
            <td colspan="2">
                <asp:TextBox ID="txtadrs" runat="server" Width="230px" Height="30px" 
                    CssClass="style4"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
                    ErrorMessage="ادخل العنوان" ControlToValidate="txtadrs" 
                    ForeColor="Red" ValidationGroup="g1"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td class="style4" width="25%">
                نوع النشاط </td>
            <td colspan="2">
                <asp:DropDownList ID="drpsection" runat="server" CssClass="style4" Height="30px" Width="234px">
                    
                </asp:DropDownList>
                <asp:CompareValidator ID="CompareValidator1" runat="server" ErrorMessage="أدخل نوع النشاط" ControlToValidate="drpsection" ForeColor="Red" Operator="NotEqual" ValidationGroup="g1" ValueToCompare="0"></asp:CompareValidator>
            </td>
        </tr>
        <tr>
            <td class="style4" width="25%">
                حالة الصرف</td>
            <td colspan="2">
               
                <asp:DropDownList ID="drpsrf" runat="server" Height="30px" Width="234px" 
                     
                    CssClass="style4">
                     <asp:ListItem Value="0">أدخل حالة الصرف</asp:ListItem>
                    <asp:ListItem Value="1">صرف</asp:ListItem>
                    <asp:ListItem Value="2">بدون صرف</asp:ListItem>
                </asp:DropDownList>
               <asp:CompareValidator ID="CompareValidator3" runat="server" ErrorMessage="ادخل حالة الصرف" ControlToValidate="drpsrf" ForeColor="Red" Operator="NotEqual" ValidationGroup="g1" ValueToCompare="0"></asp:CompareValidator>
                 
                
                
            </td>
        </tr>
        <tr>
            <td class="style4" width="25%">
                الكــــردون</td>
            <td colspan="2">
               
                <asp:DropDownList ID="drpdstnc" runat="server" Height="30px" Width="234px" 
                     
                    CssClass="style4">
                    <asp:ListItem Value="0">حدد المسافة</asp:ListItem>
                     <asp:ListItem Value="1">داخل الكردون</asp:ListItem>
                    <asp:ListItem Value="2">خارج الكردون</asp:ListItem>
                </asp:DropDownList>
               <asp:CompareValidator ID="CompareValidator4" runat="server" ErrorMessage="حدد الوضع من الكردون" ControlToValidate="drpdstnc" ForeColor="Red" Operator="NotEqual" ValidationGroup="g1" ValueToCompare="0"></asp:CompareValidator>
                 
                
                
            </td>
        </tr>
      <tr>
            <td class="style4" width="25%">
                المـســـافـة</td>
            <td colspan="2">
                <asp:TextBox ID="txtdstnc" runat="server" Height="30px" 
                    CssClass="style4" Width="128px"></asp:TextBox>
            
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" 
                    ErrorMessage="ادخل المسافة" ControlToValidate="txtdstnc" 
                    ForeColor="Red" ValidationGroup="g1"></asp:RequiredFieldValidator>
            </td>
        </tr>
          <tr>
            <td class="style4" width="25%">
                رقم الهاتف</td>
            <td colspan="2">
                <asp:TextBox ID="txtphon" runat="server" Height="30px" 
                    CssClass="style4" Width="128px"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" 
                    ErrorMessage="ادخل رقم الهاتف" ControlToValidate="txtphon" 
                    ForeColor="Red" ValidationGroup="g1"></asp:RequiredFieldValidator>
            </td>
        </tr>
       <tr>
            <td class="style4" width="25%">
                رصيد سابق</td>
            <td colspan="2">
                <asp:TextBox ID="txtblnc" runat="server" Height="30px" 
                    CssClass="style4" Width="128px"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" 
                    ErrorMessage="ادخل الرصيد سابق" ControlToValidate="txtblnc" 
                    ForeColor="Red" ValidationGroup="g1"></asp:RequiredFieldValidator>
            </td>
        </tr>
         <tr>
            <td class="style4" width="25%">
               تسجيل ملاحظه</td>
            <td colspan="2">
                <asp:TextBox ID="txtnots" runat="server" Height="30px" 
                    CssClass="style4" Width="250px"></asp:TextBox>
               
            </td>
        </tr>
        <tr>
        <td width="25%">
                &nbsp;</td>
            <td>
                <asp:Button ID="Button1" runat="server" 
                    Text="إضـافـة عـمـيـل" Width="90px"  
                    Height="30px" OnClick="Button1_Click" ValidationGroup="g1" />
                <asp:Button ID="Button5" runat="server" Height="30px" 
                    Text="تــــعـــــديــــــل" Width="90px" OnClick="Button5_Click"  />
                &nbsp;&nbsp;
                <asp:Label ID="Label5" runat="server" Text="تم الحفظ بكود" Visible="False"></asp:Label>
                &nbsp;
                <asp:Label ID="Label1" runat="server" Visible="False"></asp:Label>
            </td>
            <td width="25%">
             &nbsp;
            </td>
        </tr>
            
        
        
    </table>
    </asp:Panel>
                    </asp:View>
                    <asp:View ID="View3" runat="server">
                    <asp:Panel ID="Panel3" runat="server" BackColor="#DFDFDF">
    <table align="center" class="style3" dir="rtl">
       <tr style="border-bottom-style: dashed"><td colspan="4" align="center" class="auto-style1" bgcolor="#DFDFDF">حجز مياه</td></tr>
       
         <tr>
            <td class="auto-style1" width="15%">
                <asp:Label ID="Label6" runat="server" Text="كود العميل"></asp:Label>
            </td>
            <td  class="auto-style2">
                
                        <asp:TextBox ID="txtrid" runat="server" CssClass="style4" Height="30px" 
                            Width="105px" ></asp:TextBox>
                    
                        <asp:Button ID="Button8" runat="server" CausesValidation="False" Height="32px"  Text="..." OnClick="Button8_Click" />
                    
                        <asp:TextBox ID="txtrid0" runat="server" CssClass="style4" Height="30px" Visible="False" Width="50px" ></asp:TextBox>
                    
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ControlToValidate="txtrid0" ErrorMessage="اختر كود العميل أولا" ForeColor="Red" ValidationGroup="g2"></asp:RequiredFieldValidator>
                    
            </td>
             <td class="style4"  width="15%">
                 رصيد ســابـق</td>
            <td width="35%">
                <asp:TextBox ID="txtrblnc" runat="server" Width="105px" Height="30px" 
                    CssClass="style4" ReadOnly="True"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="style4" width="15%">
                <asp:Label ID="Label7" runat="server" Text="الاســــــم"></asp:Label>
            </td>
            <td width="35%">
                <asp:TextBox ID="txtrname" runat="server" Height="30px" 
                    CssClass="style4" Width="240px" ReadOnly="True"></asp:TextBox>
            </td>
             <td class="style4"  width="15%">
                 نوع النشاط<asp:TextBox ID="txtrcat0" runat="server" CssClass="style4" Height="30px" Visible="False" Width="20px"></asp:TextBox>
            </td>
            <td width="35%">
                <asp:TextBox ID="txtrcat" runat="server" Width="240px" Height="30px" 
                    CssClass="style4" ReadOnly="True"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="auto-style1" width="25%">
                العنــــوان</td>
            <td  class="auto-style2">
                <asp:TextBox ID="txtradrs" runat="server" Width="240px" Height="30px" 
                    CssClass="style4" ReadOnly="True"></asp:TextBox>
            </td>
             <td class="style4"  width="15%">
                 حالة الصـرف</td>
            <td width="35%">
                <asp:TextBox ID="txtrsrf" runat="server" Width="240px" Height="30px" 
                    CssClass="style4" ReadOnly="True"></asp:TextBox>
            </td>
        </tr>
       
     
           <tr>
            <td class="style4" width="25%">
                الكــــردون</td>
            <td class="style4">
                
                <asp:TextBox ID="txtkrdon" runat="server" Height="30px" Width="240px" 
                    CssClass="style4" ReadOnly="True"></asp:TextBox>
                
            </td>
            <td class="style4" width="25%">
                المـســـافـة</td>
               <td width="25%">
                   <asp:TextBox ID="txtrdstnc" runat="server" CssClass="style4" Height="30px" Width="105px" ReadOnly="True"></asp:TextBox>
               </td>
        </tr>
           <tr>
            <td class="style4" width="25%">
                نـــقــــــل</td>
            <td class="style4">
                
                <asp:DropDownList ID="drpnkl" runat="server" CssClass="style4" Height="30px" Width="245px">
                    <asp:ListItem Value="0">حدد نوع النقل</asp:ListItem>
                    <asp:ListItem Value="1">نقل الشركة</asp:ListItem>
                    <asp:ListItem Value="2">نقل خاص</asp:ListItem>
                </asp:DropDownList>
                
                
                <asp:CompareValidator ID="CompareValidator5" runat="server" ErrorMessage="حدد نوع النقل" ControlToValidate="drpnkl" ForeColor="Red" Operator="NotEqual" ValidationGroup="g2" ValueToCompare="0"></asp:CompareValidator>
            </td>
            <td class="style4" width="25%">
                تــا ريــــخ</td>
               <td width="25%">
                   <asp:TextBox ID="txtrdat" runat="server" CssClass="style4" Height="30px" Width="105px" ValidationGroup="btn11" Enabled="False"></asp:TextBox>
                   <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ControlToValidate="txtrdat" ErrorMessage="ادخل االتاريخ" Font-Bold="True" ForeColor="Red" ValidationGroup="g2"></asp:RequiredFieldValidator>
               </td>
        </tr>
         <tr>
            <td class="auto-style3" width="25%">
                الحـمــولة</td>
            <td class="auto-style3">
                
                <asp:TextBox ID="txtqnt" runat="server" Height="30px" Width="105px" 
                    CssClass="style4" ValidationGroup="btn11"></asp:TextBox>
                
                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtqnt" ErrorMessage="ادخل الحمولة" ForeColor="Red" ValidationGroup="g2"></asp:RequiredFieldValidator>
                
            </td>
            <td class="auto-style3" width="25%">
                الــعـــدد </td>
               <td width="25%"  class="style4">
                   <asp:TextBox ID="txtnum" runat="server" CssClass="style4" Height="30px" Width="105px" ></asp:TextBox>
                   <asp:Button ID="Button11" runat="server"  Height="32px"  Text="+" OnClick="Button11_Click" ValidationGroup="g2" Enabled="False" />
                   <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" 
                    ErrorMessage="ادخل المسافة" ControlToValidate="txtnum" 
                    ForeColor="Red" ValidationGroup="g2"></asp:RequiredFieldValidator>
               </td>
        </tr>
          
      
        <tr>
             <td width="25%">
            <td align="right" colspan="3" valign="bottom">
                <asp:GridView ID="grdrcvd" runat="server" BackColor="White" 
                                                    BorderColor="#999999" BorderStyle="None" BorderWidth="1px" CellPadding="3" 
                                                    GridLines="Vertical" AutoGenerateColumns="False" DataKeyNames="idnt" DataSourceID="SqlDataSource1" 
                                                     >
                                                    <AlternatingRowStyle BackColor="#DCDCDC" />
                                                    <Columns>
                                                        <asp:BoundField DataField="idnt" HeaderText="" SortExpression="idnt" Visible="False" />
                                                        <asp:BoundField DataField="qunt" HeaderText="الحمولة" SortExpression="qunt" />
                                                        <asp:BoundField DataField="num" HeaderText="العدد" SortExpression="num" />
                                                        
                                              <asp:CommandField ShowEditButton="True" EditText="تعديل" DeleteText="حذف" 
                            ShowDeleteButton="True" />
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
                
                <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" SelectCommand="SELECT [idnt], [qunt], [num] FROM [QuntRsrvd] WHERE (([id] = @id) AND ([dat] = @dat) AND ([done] = 0)) ORDER BY [idnt]"
                    DeleteCommand="DELETE FROM [QuntRsrvd] WHERE [idnt] = @idnt" 
                    UpdateCommand="UPDATE [QuntRsrvd] SET [qunt] = @qunt,[num] = @num WHERE [idnt] = @idnt"
                    >
                    <DeleteParameters>
                        <asp:Parameter Name="idnt" Type="Int32" />
                    </DeleteParameters>
                   
                    <UpdateParameters>
                        <asp:Parameter Name="idnt" Type="Int32" />
                        <asp:Parameter Name="qunt" Type="Decimal" />
                        <asp:Parameter Name="num" Type="Decimal" />
                        
                    </UpdateParameters>
                    <SelectParameters>
                        <asp:ControlParameter ControlID="txtrid0" Name="id" PropertyName="Text" Type="Int32" />
                        <asp:ControlParameter ControlID="txtrdat" Name="dat" PropertyName="Text" Type="String" />
                    </SelectParameters>
                </asp:SqlDataSource>
                
            </td>
            
        </tr>
         
        <tr>
        <td width="15%" class="auto-style3">
                رصيد محجوز</td>
            <td width="35%">
                
               
                <asp:TextBox ID="txtrblncrcvd" runat="server" CssClass="style4" Height="30px" Width="105px" ReadOnly="True"></asp:TextBox>
            </td>
            <td width="15%" class="auto-style3">
                الــقــيــمـــة</td>
             <td width="35%">
                 <asp:TextBox ID="txtvlue" runat="server" CssClass="style4" Height="30px" Width="105px" ReadOnly="True"></asp:TextBox>
            </td>
        </tr>
<tr>
        <td width="15%" class="auto-style3">
                نوع الدفع</td>
            <td width="35%">
                
              <asp:DropDownList ID="drppaykind" runat="server" CssClass="style4" Height="30px" Width="245px">
                    <asp:ListItem Value="0">حدد نوع الدفع</asp:ListItem>
                    <asp:ListItem Value="1">نقدي</asp:ListItem>
                    <asp:ListItem Value="2">شيك</asp:ListItem>
                    <asp:ListItem Value="3">تحويل بنكى</asp:ListItem>
                    <asp:ListItem Value="4">إيداع نقدية</asp:ListItem>
                   <asp:ListItem Value="5">حكومى</asp:ListItem>
                </asp:DropDownList>
                
                
                <asp:CompareValidator ID="CompareValidator2" runat="server" ErrorMessage="حدد نوع الدفع" ControlToValidate="drppaykind" ForeColor="Red" Operator="NotEqual" ValidationGroup="g3" ValueToCompare="0"></asp:CompareValidator>
  
               
            </td>
            <td width="15%" class="auto-style3">رقم أمر الدفع/الشيك
                </td>
             <td width="35%">
                 <asp:TextBox ID="txtnumorder" runat="server" CssClass="style4" Height="30px" Width="105px" ></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="auto-style3" width="25%">
                تاريخ التحويل/الإستحقاق</td>
            <td class="auto-style3">
                
                <asp:TextBox ID="txtdatconvrt" runat="server" Height="30px" Width="105px" 
                    CssClass="style4" ValidationGroup="btn11"></asp:TextBox>
                
              <!--  <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ControlToValidate="txtqnt" ErrorMessage="ادخل الحمولة" ForeColor="Red" ValidationGroup="g2"></asp:RequiredFieldValidator>
                -->
            </td>
            <td class="auto-style3" width="25%">
                اسم البنك </td>
               <td width="25%"  class="style4">
                   <asp:TextBox ID="txtbnk" runat="server" CssClass="style4" Height="30px" Width="105px" ></asp:TextBox>
                   
                 <!--  <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" 
                    ErrorMessage="ادخل المسافة" ControlToValidate="txtnum" 
                    ForeColor="Red" ValidationGroup="g2"></asp:RequiredFieldValidator> -->
               </td>
        </tr>
        <tr>
        <td width="15%">
                &nbsp;</td>
            <td width="35%">
                
               
                &nbsp;</td>
            <td width="15%">
                &nbsp;</td>
             <td width="35%">
                <asp:Button ID="btnrcv" runat="server" 
                    Text="حـــــفــــــــــظ" Width="90px"  
                    Height="30px" OnClick="btnrcv_Click" ValidationGroup="g3"  />
                 <asp:Label ID="lblidop" runat="server" Text="Label"></asp:Label>
            </td>
        </tr>
            
        
        
    </table>
    </asp:Panel>
                    </asp:View>
                    <asp:View ID="View4" runat="server">
                        
                                <asp:Panel ID="Panel4" runat="server" BackColor="#DFDFDF">
                                    <table align="center" class="style3" dir="rtl">
                                       <tr><td colspan="2" align="center" class="auto-style1" bgcolor="#DFDFDF">بيان بالمنصرف</td></tr></table>
                                        <table align="center" class="style3" dir="rtl">
                                         <tr>
                                            <td align="right"  width="20%">
                                                بيان بالمنصرف عن فترة من
                                               </td>
                                             <td>
                                                 <asp:TextBox ID="txtdatfrom" runat="server" style="font-size: large" Width="115px"></asp:TextBox>
                                                &nbsp;&nbsp; إلي&nbsp;&nbsp;
                                                <asp:TextBox ID="txtdateto" runat="server" style="font-size: large" Width="115px"></asp:TextBox>
                                                 </td>
                                                 <td>
                                                <asp:Button ID="btmdate" runat="server" Text="عرض"  Width="53px" OnClick="btmdate_Click" />
                                             </td>
                                           
                                        </tr>
                                        <tr>
                                            <td align="right"  width="20%">
                                                بيان بالمنصرف لفئة
                                                </td>
                                            <td>
                                                <asp:DropDownList ID="drpcatmnsrf" runat="server" Width="107px" 
                                                    >
                                                   
                                                     </asp:DropDownList>     
                                               </td>
                                            <td>
                                                <asp:Button ID="Button6" runat="server"  
                                                    Text="عرض" Width="53px" />
                                                
                                            </td>
                                        </tr>
                                       <tr>
                                           <td>بيان بالمنصرف لعميل</td>
                                           <td> <asp:TextBox ID="txtidmnsrf" runat="server" style="font-size: large" 
                                                    Width="75px"></asp:TextBox></td>
                                           <td><asp:Button ID="Button7" runat="server"  
                                                    Text="عرض" Width="53px" /></td>
                                       </tr>
                                             <tr>
                                            <td align="right" colspan="3" valign="bottom">
                                                <dx:ASPxGridView ID="ASPxGridView1" runat="server"  DataSourceID="SqlDataSource3" KeyFieldName="IdCopon" Theme="Office2010Silver">
                                                    <Settings ShowFilterRow="True" ShowGroupPanel="True" />
                                                    <settingspopup>
                                                    <headerfilter minheight="140px">
                                                    </headerfilter>
                                                    </settingspopup>
                                                    <SettingsSearchPanel Visible="True" />
                                                    <Columns>
                                                        <dx:GridViewCommandColumn ShowClearFilterButton="True" VisibleIndex="0"></dx:GridViewCommandColumn>
                                                        <dx:GridViewDataTextColumn FieldName="IdKzna" VisibleIndex="1"></dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn FieldName="IdOp" VisibleIndex="2"></dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn FieldName="IdCopon" ReadOnly="True" VisibleIndex="3"></dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn FieldName="id" VisibleIndex="4"></dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn FieldName="nam" VisibleIndex="5"></dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn FieldName="CatId" VisibleIndex="6"></dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn FieldName="SecName" VisibleIndex="7"></dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn FieldName="qunt" VisibleIndex="8"></dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn FieldName="DatHgz" VisibleIndex="9"></dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn FieldName="DatSrf" VisibleIndex="10"></dx:GridViewDataTextColumn>
                                                    </Columns>
                                                </dx:ASPxGridView>
                                               
                                                <asp:SqlDataSource ID="SqlDataSource3" runat="server" ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" SelectCommand="SELECT [IdKzna], [IdOp], [IdCopon], [id], [nam], [CatId], [SecName], [qunt], [DatHgz], [DatSrf] FROM [CoponsHistoryView]"></asp:SqlDataSource>
                                               
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                       
                    </asp:View>


                     <asp:View ID="View5" runat="server">
                        
                                <asp:Panel ID="Panel5" runat="server" BackColor="#DFDFDF" GroupingText="الأغـــربـــة">
                                    <table align="center" class="style4" dir="rtl">
                                        <tr>
                                            <td class="auto-style2">حـدد الغـراب</td>
                                            <td class="auto-style3">
                                                <asp:DropDownList ID="DropDownList2" runat="server" datasourceid="SqlDataSource2" DataTextField="korn" DataValueField="id" Width="128px">
                                                </asp:DropDownList>
                                                <asp:SqlDataSource ID="SqlDataSource2" runat="server" ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" SelectCommand="SELECT * FROM [kor] ORDER BY [id]"></asp:SqlDataSource>
                                            </td>
                                            <td class="auto-style2">التاريخ</td>
                                            <td class="auto-style3">
                                                <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:Button ID="Button12" runat="server" onclick="Button12_Click" Text="طـبـاعــــة" />
                                            </td>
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
