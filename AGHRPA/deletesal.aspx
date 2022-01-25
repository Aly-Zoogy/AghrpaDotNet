<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="deletesal.aspx.cs" Inherits="AGHRPA.deletesal" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .style3
        {
            width: 789px;
        }
      
      
        .auto-style1 {
            font-size: large;
        }
      
      
        </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Panel ID="Panel1" runat="server" BackColor="#DFDFDF">
    <table align="center" class="style3" dir="rtl">
        <tr><td colspan="3" align="center" class="auto-style1" bgcolor="#DFDFDF">حـــــذف إيـصــــال خــاص</td></tr>
            <tr><td align="left" colspan="3"  bgcolor="#DFDFDF">
                <asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click"> &lt;&lt;=back</asp:LinkButton>
            </td>
        </tr>
        <tr>
            <td colspan="3">
                 <table align="center" class="style3" dir="rtl">
        <tr>
            <td  width="15%">
                <asp:Label ID="Label6" runat="server" Text="رقم الإيصال"></asp:Label>
            </td>
            <td  class="auto-style2">
                
                        <asp:TextBox ID="txtidop" runat="server" CssClass="style4" Height="30px" 
                            Width="105px" ></asp:TextBox>
                    
                        <asp:Button ID="Button8" runat="server" Height="32px"  Text="..."  ValidationGroup="g2" OnClick="Button8_Click"  />
                    
                        <asp:TextBox ID="txtidop0" runat="server" CssClass="style4" Height="30px" Visible="False" Width="50px" ValidationGroup="btn11"></asp:TextBox>
                    
                        
                    
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ControlToValidate="txtidop" ErrorMessage="ادخل رقم الطلب" Font-Bold="True" ForeColor="Red" ValidationGroup="g2"></asp:RequiredFieldValidator>
                    
                        
                    
            </td>
             <td class="style4"  width="15%">
                 كود العميل</td>
            <td width="35%">
                <asp:TextBox ID="txtid" runat="server" Width="105px" Height="30px" 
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
                 نـوع النشـــاط</td>
            <td width="35%">
                <asp:TextBox ID="txtrcat" runat="server" Width="240px" Height="30px" 
                    CssClass="style4" ReadOnly="True"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td  width="25%">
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
                   <asp:TextBox ID="txtdstnc" runat="server" CssClass="style4" Height="30px" Width="105px" ReadOnly="True"></asp:TextBox>
               </td>
        </tr>
           <tr>
            <td class="style4" width="25%">
                نـــقــــــل</td>
            <td class="style4">
                
                <asp:TextBox ID="txtnkl" runat="server" CssClass="style4" Height="30px" Width="240px" ReadOnly="True"></asp:TextBox>
                
            </td>
            <td class="style4" width="25%">
                تــا ريــــخ</td>
               <td width="25%">
                   <asp:TextBox ID="txtrdat" runat="server" CssClass="style4" Height="30px" Width="105px" ValidationGroup="btn11"></asp:TextBox>
               </td>
        </tr>
        
          
      
        <tr>
             <td width="25%">
            <td align="right" colspan="3" valign="bottom">
                <asp:GridView ID="grdrcvd" runat="server" BackColor="White" 
                                                    BorderColor="#999999" BorderStyle="None" BorderWidth="1px" CellPadding="3" 
                                                    GridLines="Vertical" AutoGenerateColumns="False" DataKeyNames="idnt" DataSourceID="SqlDataSource1" Width="40%" 
                                                     >
                                                    <AlternatingRowStyle BackColor="#DCDCDC" />
                                                    <Columns>
                                                        <asp:BoundField DataField="idnt" HeaderText="" SortExpression="idnt" Visible="False" />
                                                        <asp:BoundField DataField="qunt" HeaderText="الحمولة" SortExpression="qunt" />
                                                        <asp:BoundField DataField="num" HeaderText="العدد" SortExpression="num" />
                                                        
                                              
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
                
                <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" SelectCommand="SELECT [idnt], [qunt], [num] FROM [QuntRsrvd] WHERE ([idop] = @idop) ORDER BY [idnt]"
                   
                    >
                    
                    <SelectParameters>
                        <asp:ControlParameter ControlID="txtidop0" Name="idop" PropertyName="Text" Type="Int32" />
                        
                    </SelectParameters>
                </asp:SqlDataSource>
                
            </td>
            
        </tr>
       
       
       <tr>
        <td width="15%" class="auto-style3">
                كود/نوع الدفع</td>
            <td width="35%">
                                
                <asp:TextBox ID="txtkindpaynum" runat="server" Height="30px" Width="80px" 
                    CssClass="style4" ValidationGroup="btn11" ReadOnly="True"></asp:TextBox>
                
                              
                <asp:TextBox ID="txtkindpaystring" runat="server" Height="30px" Width="150px" 
                    CssClass="style4" ValidationGroup="btn11" ReadOnly="True"></asp:TextBox>
                
              
                &nbsp;</td>
            <td width="15%" class="auto-style3">رقم أمر الدفع/الشيك
                </td>
             <td width="35%">
                 <asp:TextBox ID="txtnumorder" runat="server" CssClass="style4" Height="30px" Width="240px" ReadOnly="True" ></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="auto-style3" width="25%">
                تاريخ التحويل/الإستحقاق</td>
            <td class="auto-style3">
                
                <asp:TextBox ID="txtdatconvrt" runat="server" Height="30px" Width="105px" 
                    CssClass="style4" ValidationGroup="btn11" ReadOnly="True"></asp:TextBox>
                
             
            </td>
            <td class="auto-style3" width="25%">
                اسم البنك </td>
               <td width="25%"  class="style4">
                   <asp:TextBox ID="txtbnk" runat="server" CssClass="style4" Height="30px" Width="240px" ReadOnly="True" ></asp:TextBox>
                   
                
               </td>
        </tr>
 <tr>
        <td width="15%">
                رصيد محجوز</td>
            <td width="35%">
                
               
                <asp:TextBox ID="txtblncrcvd" runat="server" CssClass="style4" Height="30px" Width="105px" ReadOnly="True"></asp:TextBox>
            </td>
            <td width="15%">
                الــقــيــمــة</td>
             <td width="35%">
                 <asp:TextBox ID="txtvlue" runat="server" CssClass="style4" Height="30px" ReadOnly="True" Width="105px"></asp:TextBox>
            </td>
        </tr>
      <!--   <tr>
        <td width="15%">
                &nbsp;</td>
            <td width="35%">
                
               
                &nbsp;</td>
            <td width="15%">
                &nbsp;</td>
             <td width="35%">
                <asp:Button ID="Button10" runat="server" 
                    Text="حـــــذف" Width="90px"  
                    Height="30px" OnClick="Button10_Click"   />
                 
            </td>
        </tr>-->
        
     
        
    </table>

            </td>
        </tr>
      <!--  <tr>
            <td class="style4" width="25%">
                مدير الخزينة</td>
            <td colspan="2">
                <asp:TextBox ID="txtname" runat="server" Height="30px" Enabled="False" 
                    CssClass="style4" Width="230px"></asp:TextBox>
                 <asp:Button ID="Button2" runat="server" CausesValidation="False" Height="32px" Text="موافق"  />
                <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ControlToValidate="txtname" ErrorMessage="ادخل الاسم" ForeColor="Red" ValidationGroup="g1"></asp:RequiredFieldValidator>
          
                 </td>
        </tr>
        <tr>
            <td class="style4" width="25%">
                المدير العام</td>
            <td colspan="2">
                <asp:TextBox ID="txtadrs" runat="server" Width="230px" Height="30px" 
                    CssClass="style4"></asp:TextBox>
               <asp:Button ID="Button3" runat="server" CausesValidation="False" Height="32px" Text="موافق"  />
                <!-- <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
                    ErrorMessage="ادخل العنوان" ControlToValidate="txtadrs" 
                    ForeColor="Red" ValidationGroup="g1"></asp:RequiredFieldValidator>-->
            </td>
        </tr>-->
      
        <tr>
        <td width="25%">
                &nbsp;</td>
            <td >
                <asp:Button ID="Button1" runat="server" 
                    Text="حـــذف" Width="90px"  
                    Height="30px" OnClick="Button1_Click" ValidationGroup="g1" />
                &nbsp;&nbsp;
                <asp:Label ID="Label5" runat="server" Text="تم الحذف" Visible="False"></asp:Label>
                &nbsp;
                <asp:Label ID="Label1" runat="server" Visible="False"></asp:Label>
            </td>
            <td width="25%">
                &nbsp;</td>
        </tr>
            
        
        
    </table>
    </asp:Panel>
</asp:Content>
