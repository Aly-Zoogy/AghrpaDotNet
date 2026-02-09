<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="KznaEsal.aspx.cs" Inherits="AGHRPA.KznaEsal" %>

<%@ Register Assembly="DevExpress.XtraReports.v19.1.Web.WebForms, Version=19.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.XtraReports.Web" TagPrefix="dx" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <title></title>
   
</head>
<body>
     <script language="javascript" type="text/javascript">
       window.location.hash = "no-back-button";
       window.location.hash = "Again-No-back-button"; //again because google chrome don't insert first hash into history
       window.onhashchange = function () { window.location.hash = "no-back-button"; }
      
</script>
    <form id="form1" runat="server">
   
        <asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click">للخلف</asp:LinkButton>
         <div>
        <dx:ASPxWebDocumentViewer ID="ASPxWebDocumentViewer1" runat="server" OnUnload="ASPxWebDocumentViewer1_Unload" AllowURLsWithJSContent="True"></dx:ASPxWebDocumentViewer>
    </div>
    </form>
</body>
</html>
