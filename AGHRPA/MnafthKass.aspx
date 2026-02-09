<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="MnafthKass.aspx.cs" Inherits="AGHRPA.MnafthKass" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .style3
        {
            width: 768px;
        }
       
        .auto-style1 {
            font-size: x-large;
        }
       
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
      &nbsp;<table class="style3"  dir="rtl">
          <tr><td colspan="2" bgcolor="#DFDFDF">
              <table ><tr><td  align="center" class="auto-style1"  width="80%">
              <asp:Label ID="Label8" runat="server" style="font-size: x-large" Text="منفذ توزيع الخاص"></asp:Label>
              </td><td width="10%" align="left">
                  <asp:LinkButton ID="LinkButton1" runat="server" OnClientClick="window.open('MnsrfKas.aspx','_blank'); return false;" Font-Size="Medium">بيان بالمنصرف</asp:LinkButton></td>
                  <td width="10%" align="left"><asp:LinkButton ID="LinkButton4" runat="server" PostBackUrl="~/morghorap.aspx" CausesValidation="False">رجوع</asp:LinkButton></td>
                      </tr></table></td></tr>
      <tr bgcolor="#DFDFDF">
          <td width="15%" valign="top">

              <asp:ListBox ID="ListBox1" runat="server" AutoPostBack="True" 
                                     
                                    EnableViewState="False" Height="294px" 
                                     style="margin-top: 0px" 
                                    Width="130px"></asp:ListBox>
          </td>
          <td width="85%" align="center">
                    <asp:Panel ID="Panel3" runat="server" BackColor="#DFDFDF">
    <table align="center" class="style3" dir="rtl">
        <tr>
            <td  width="15%">
                <asp:Label ID="Label6" runat="server" Text="رقم الحجز"></asp:Label>
            </td>
            <td  class="auto-style2">
                
                        <asp:TextBox ID="txtidop" runat="server" CssClass="style4" Height="30px" 
                            Width="105px" ></asp:TextBox>
                    
                        <asp:Button ID="Button8" runat="server" CausesValidation="False" Height="32px"  Text="..." OnClick="Button8_Click"  />
                    
                        <asp:TextBox ID="txtidop0" runat="server" CssClass="style4" Height="30px" Visible="False" Width="50px" ValidationGroup="btn11"></asp:TextBox>
                    
                        
                    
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
                تاريخ الحجز</td>
               <td width="25%">
                   <asp:TextBox ID="txtrdat" runat="server" CssClass="style4" Height="30px" Width="105px" ValidationGroup="btn11" ReadOnly="True"></asp:TextBox>
               </td>
        </tr>
        
            <tr>
            <td class="style4" width="25%">
                الحمولة<br /> </td>
            <td class="style4">
                
                <asp:TextBox ID="txtlod" runat="server" CssClass="style4" Height="30px" Width="105px" ReadOnly="True"></asp:TextBox>
                
            </td>
            <td class="style4" width="25%">
                تاريخ الصرف</td>
               <td width="25%">
                   <asp:TextBox ID="txtdatsrf" runat="server" CssClass="style4" Height="30px"  Width="105px"></asp:TextBox>
                   <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ControlToValidate="txtdatsrf" ErrorMessage="ادخل االتاريخ"  ForeColor="Red" ValidationGroup="g1"></asp:RequiredFieldValidator>
                   <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtdatsrf" ErrorMessage="التاريخ غير صحيح" ForeColor="Red" ValidationExpression="^(?:(?:31(\/|-|\.)(?:0?[13578]|1[02]))\1|(?:(?:29|30)(\/|-|\.)(?:0?[13-9]|1[0-2])\2))(?:(?:1[6-9]|[2-9]\d)?\d{2})$|^(?:29(\/|-|\.)0?2\3(?:(?:(?:1[6-9]|[2-9]\d)?(?:0[48]|[2468][048]|[13579][26])|(?:(?:16|[2468][048]|[3579][26])00))))$|^(?:0?[1-9]|1\d|2[0-8])(\/|-|\.)(?:(?:0?[1-9])|(?:1[0-2]))\4(?:(?:1[6-9]|[2-9]\d)?\d{2})$"></asp:RegularExpressionValidator>
               </td>
        </tr>
      
     
       
        <tr>
        <td width="15%">
                رصيد محجوز</td>
            <td width="35%">
                
               
                <asp:TextBox ID="txtblncrcvd" runat="server" ReadOnly="True" CssClass="style4" Height="30px" Width="105px"></asp:TextBox>
            </td>
            <td width="15%">
                منفذ الصرف</td>
             <td width="35%">
                 <asp:DropDownList ID="drpmnfth" runat="server" Height="30px" Width="110px">
                 </asp:DropDownList>
                 <asp:CompareValidator ID="CompareValidator1" runat="server" ErrorMessage="اختر الغراب" ControlToValidate="drpmnfth" ForeColor="Red" Operator="NotEqual" ValidationGroup="g1" ValueToCompare="اختر الغراب"></asp:CompareValidator>
            </td>
        </tr>
        <tr>
        <td width="15%">
                رقم السيارة</td>
            <td width="35%">
                
               
                <asp:TextBox ID="txtcar" runat="server" CssClass="style4" Height="30px"  Width="105px"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" 
                    ErrorMessage="ادخل رقم السيارة" ControlToValidate="txtcar" 
                    ForeColor="Red" ValidationGroup="g1"></asp:RequiredFieldValidator>
            </td>
            <td width="15%">
                &nbsp;</td>
             <td width="35%">
                <asp:Button ID="btnrcv" runat="server" 
                    Text="حـــــفــــــــــظ" Width="90px"  
                    Height="30px" OnClick="btnrcv_Click" Enabled="False" ValidationGroup="g1"   />
                    <p>
                 <asp:Label ID="lblError" runat="server" Text="Label" Visible="false"></asp:Label>
             </td>
        </tr>
            
        
        
    </table>
    </asp:Panel>


                                              </td>
      </tr></table>

</asp:Content>
