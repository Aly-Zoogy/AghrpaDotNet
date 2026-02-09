<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="RservedCopons.aspx.cs" Inherits="AGHRPA.RservedCopons" %>

<%@ Register Assembly="DevExpress.Web.v19.1, Version=19.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div bgcolor="#DFDFDF" style="font-weight: 700; text-align: center; font-size: large">بونات تحت الصرف</div>
     <div dir="ltr"><asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click" > &lt;&lt;=back</asp:LinkButton></div>
     <div dir="rtl">
    <dx:ASPxGridView ID="ASPxGridView1" runat="server" AutoGenerateColumns="False" DataSourceID="SqlDataSource1" KeyFieldName="IdCopon">
        <Settings ShowFilterRow="True" ShowGroupPanel="True" />
        <SettingsPopup>
            <HeaderFilter MinHeight="140px">
            </HeaderFilter>
        </SettingsPopup>
        <SettingsSearchPanel Visible="True" />
        <Columns>
            <dx:GridViewCommandColumn ShowClearFilterButton="True" VisibleIndex="0">
            </dx:GridViewCommandColumn>
            <dx:GridViewDataTextColumn Caption="رقم الايصال" FieldName="IdKzna" VisibleIndex="1">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="رقم الطلب" FieldName="IdOp" VisibleIndex="2">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="مسلسل البون" FieldName="IdCopon" ReadOnly="True" VisibleIndex="5">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="كود العميل" FieldName="id" VisibleIndex="3">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="اسم العميل" FieldName="nam" VisibleIndex="4">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="كود الفئة" FieldName="CatId" VisibleIndex="8">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="كود النشاط" FieldName="SecId" VisibleIndex="9">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="النشاط" FieldName="SecName" VisibleIndex="10">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="الحمولة" FieldName="qunt" VisibleIndex="6">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataDateColumn Caption="تاريخ الحجز" FieldName="DateHgz" VisibleIndex="7">
            </dx:GridViewDataDateColumn>
        </Columns>
    </dx:ASPxGridView>
    <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" SelectCommand="SELECT [IdKzna], [IdOp], [IdCopon], [id], [nam], [CatId], [SecId], [SecName], [qunt], [DateHgz] FROM [CoponsView] ORDER BY [IdCounter]"></asp:SqlDataSource>
</div>
</asp:Content>
