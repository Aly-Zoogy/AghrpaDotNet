<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="ReviewMnsrfAhaly.aspx.cs" Inherits="AGHRPA.ReviewMnsrfAhaly" %>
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
    <div dir="ltr" bgcolor="#DFDFDF"><asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click" > &lt;&lt;=back</asp:LinkButton></div>
     <table align="center" class="style3" dir="rtl" bgcolor="#DFDFDF" DefaultButton="Button1">
        <tr><td colspan="3" align="center" class="auto-style1" >مراجعة إيصالات أهالى</td></tr>
        <tr><td>أدخل الباركود</td><td><asp:TextBox ID="txtparcode" runat="server" CssClass="style4" Height="30px" 
                            Width="228px" ></asp:TextBox></td>
            <td><asp:Button ID="Button1" runat="server"  ValidationGroup="g1" Height="32px" Text="تــم" OnClick="Button1_Click"   />
                 <asp:RequiredFieldValidator ID="RequiredFieldValidatorid" runat="server" ControlToValidate="txtparcode" ErrorMessage="ادخل الكود " ForeColor="Red" ValidationGroup="g1"></asp:RequiredFieldValidator>
                    
            </td>
        </tr>
    </table>
</asp:Content>
