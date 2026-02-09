<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="rep_home_done.aspx.cs" Inherits="AGHRPA.rep_home_done" %>
<%@ Register assembly="DevExpress.Web.v19.1, Version=19.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web" tagprefix="dx" %>
<%@ Register assembly="DevExpress.Web.v19.1" namespace="DevExpress.Web" tagprefix="dx" %>
<%@ Register assembly="DevExpress.XtraReports.v19.1.Web.WebForms" namespace="DevExpress.XtraReports.Web" tagprefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <dx:ASPxWebDocumentViewer ID="ASPxWebDocumentViewer1" runat="server">
    </dx:ASPxWebDocumentViewer>


    


    <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" SelectCommand="
       set language british SELECT id,nam,qunt,ghrp,dat_endtw from korap where convert(date,dat_endtw,103)=
        @d and ghrpmnsrfn=@k">
        <SelectParameters>
            <asp:QueryStringParameter Name="d" QueryStringField="d" />
            <asp:QueryStringParameter Name="k" QueryStringField="k" />
        </SelectParameters>
    </asp:SqlDataSource>

</asp:Content>
