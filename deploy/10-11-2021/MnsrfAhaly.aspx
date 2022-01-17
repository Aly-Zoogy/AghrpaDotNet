<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="MnsrfAhaly.aspx.cs" Inherits="AGHRPA.MnsrfAhaly" %>

<%@ Register Assembly="DevExpress.Web.v19.1, Version=19.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
   
        <div dir="ltr"><asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click" > &lt;&lt;=back</asp:LinkButton></div>
     <div dir="rtl">
    
         <dx:ASPxGridView ID="ASPxGridView1" runat="server" AutoGenerateColumns="False" DataSourceID="SqlDataSource1" EnableTheming="True" Theme="Office2010Silver">
             <Settings ShowFilterRow="True" ShowGroupPanel="True" />
<SettingsPopup>
<HeaderFilter MinHeight="140px"></HeaderFilter>
</SettingsPopup>
             <SettingsSearchPanel Visible="True" />
             <Columns>
                 <dx:GridViewCommandColumn ShowClearFilterButton="True" VisibleIndex="0">
                 </dx:GridViewCommandColumn>
                 <dx:GridViewDataTextColumn Caption="رقم الإيصال" FieldName="id" VisibleIndex="1">
                 </dx:GridViewDataTextColumn>
                 <dx:GridViewDataTextColumn Caption="الاسم" FieldName="nam" VisibleIndex="2">
                 </dx:GridViewDataTextColumn>
                 <dx:GridViewDataTextColumn Caption="العنوان" FieldName="adrs" VisibleIndex="4">
                 </dx:GridViewDataTextColumn>
                 <dx:GridViewDataTextColumn Caption="تليفون1" FieldName="phon" VisibleIndex="5">
                 </dx:GridViewDataTextColumn>
                 <dx:GridViewDataTextColumn Caption="الحمولة" FieldName="qunt" VisibleIndex="7">
                 </dx:GridViewDataTextColumn>
                 <dx:GridViewDataTextColumn Caption="جهة الحجز" FieldName="ghrpt" VisibleIndex="8">
                 </dx:GridViewDataTextColumn>
                 <dx:GridViewDataDateColumn Caption="تاريخ الحجز" FieldName="dat_hgz" VisibleIndex="9">
                 </dx:GridViewDataDateColumn>
                 <dx:GridViewDataTextColumn Caption="السائق" FieldName="drivr" VisibleIndex="10">
                 </dx:GridViewDataTextColumn>
               <!--  <dx:GridViewDataDateColumn Caption="تاريخ التوزيع" FieldName="dat_tw" VisibleIndex="11">
                 </dx:GridViewDataDateColumn>-->
                 <dx:GridViewDataDateColumn Caption="تاريخ التوزيع" FieldName="dat_endtw" VisibleIndex="12">
                 </dx:GridViewDataDateColumn>
                 <dx:GridViewDataTextColumn Caption="نوع الحجز" FieldName="kind" VisibleIndex="13">
                 </dx:GridViewDataTextColumn>
                 <dx:GridViewDataTextColumn FieldName="الرقم" VisibleIndex="14">
                 </dx:GridViewDataTextColumn>
                 <dx:GridViewDataTextColumn Caption="جهة الصرف" FieldName="ghrpmnsrf" VisibleIndex="15">
                 </dx:GridViewDataTextColumn>
                 <dx:GridViewDataTextColumn Caption="رقم المنفذ" FieldName="port" VisibleIndex="16">
                 </dx:GridViewDataTextColumn>
                 <dx:GridViewDataTextColumn Caption="مراجعة" FieldName="review" VisibleIndex="17">
                 </dx:GridViewDataTextColumn>
             </Columns>
         </dx:ASPxGridView>
         <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" SelectCommand="SELECT [id], [nam], [plac], [adrs], [phon], [phon2], [qunt], [ghrpt], [dat_hgz], [drivr], [dat_tw], [dat_endtw], [kind], [num], [ghrpmnsrf], [port], [review] FROM [korap] ORDER BY [id], [dat_hgz]"></asp:SqlDataSource>
</div>
</asp:Content>
