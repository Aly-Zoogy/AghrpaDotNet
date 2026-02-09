<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="MoragetMonsrf.aspx.cs" Inherits="AGHRPA.MoragetMonsrf" %>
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
    <table class="style3"  dir="rtl">
          <tr><td colspan="2" bgcolor="#DFDFDF">
              <table ><tr>
                  <td width="10%" align="left">
                  <asp:LinkButton ID="LinkButton2" runat="server"  Font-Size="Medium" OnClick="LinkButton2_Click" >Back</asp:LinkButton></td><td  align="center" class="auto-style1"  width="80%">
              <asp:Label ID="Label8" runat="server" style="font-size: x-large" Text="مـــنــــــافـــذ التـــــوزيـــــــــع(نـظام الخاص)"></asp:Label>
                  <br />
                  مراجعة المنصرف</td><td width="10%" align="left">
                  <asp:LinkButton ID="LinkButton1" runat="server"  Font-Size="Medium" OnClick="LinkButton1_Click">بيان بالمنصرف</asp:LinkButton></td></tr></table></td></tr>
      <tr bgcolor="#DFDFDF">
          <td colspan="2" bgcolor="#DFDFDF">

            
         
         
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
                 &nbsp;</td>
            <td width="35%">
                &nbsp;</td>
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
                    Height="30px"  Enabled="False" ValidationGroup="g1" Visible="False"/></td>
        </tr>
            
        
        
    </table>
    </asp:Panel>


                                              </td>
      </tr></table>
</asp:Content>
