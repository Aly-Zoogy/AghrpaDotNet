<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="KazynaKasSerch.aspx.cs" Inherits="AGHRPA.KazynaKasSerch" %>

<%@ Register Assembly="DevExpress.Web.v19.1, Version=19.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .auto-style1 {
            text-align: center;
            font-size: large;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="auto-style1"><strong>بيان بإيصالات الخاص</strong></div>
    <div dir="ltr"><asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click" > &lt;&lt;=back</asp:LinkButton></div>
    <div dir="rtl">
        <dx:ASPxGridView ID="ASPxGridView1" runat="server" AutoGenerateColumns="False" DataSourceID="SqlDataSource1" KeyFieldName="IdKzna">
           <settingspager alwaysshowpager="True">
           </settingspager>
             <Settings ShowFilterRow="True" ShowGroupPanel="True"  ShowFilterBar="Visible" ShowFilterRowMenu="True" ShowFooter="True" />
            <SettingsDataSecurity AllowDelete="False" AllowEdit="False" AllowInsert="False" />
<SettingsPopup>
<HeaderFilter MinHeight="140px"></HeaderFilter>
</SettingsPopup>
            <SettingsSearchPanel Visible="True" />
            <Columns>
                <dx:GridViewCommandColumn SelectAllCheckboxMode="Page" ShowSelectCheckbox="True" VisibleIndex="0">
                </dx:GridViewCommandColumn>
                <dx:GridViewDataTextColumn Caption="رقم الايصال" FieldName="IdKzna" ReadOnly="True" VisibleIndex="1">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="اسم العميل" FieldName="nam" VisibleIndex="2">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="كود العميل" FieldName="id" VisibleIndex="3">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="التاريخ" FieldName="dat" VisibleIndex="15">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="مسئول الخزينة" FieldName="UserName" VisibleIndex="16">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="الفئة" FieldName="SecName" VisibleIndex="4">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="سعر المتر" FieldName="MtrPrice" VisibleIndex="5">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="الحمولة" FieldName="Qunt" VisibleIndex="6">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="مياه" FieldName="water" VisibleIndex="7">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="تنظيمي" FieldName="tnzemy" VisibleIndex="8">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="صرف" FieldName="srf" VisibleIndex="9">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="نقل" FieldName="nkl" VisibleIndex="10">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="مصاريف إدارية" FieldName="MEdaria" VisibleIndex="11">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="ضريبة" FieldName="tax" VisibleIndex="12">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="فروق" FieldName="frok" VisibleIndex="13">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="الإجمالي" FieldName="total" VisibleIndex="14">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="نوع الدفع" FieldName="kindpaystring" VisibleIndex="17">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="رقم الشيك" FieldName="ordernum" VisibleIndex="18">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="اسم البنك" FieldName="bankname" VisibleIndex="19">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="تاريخ التحويل" FieldName="datconvert" VisibleIndex="20">
                </dx:GridViewDataTextColumn>
            </Columns>
            <totalsummary>
                 <dx:ASPxSummaryItem FieldName="id" ShowInGroupFooterColumn="العدد" SummaryType="Count" />
                 <dx:ASPxSummaryItem FieldName="Qunt" ShowInGroupFooterColumn="الحمولة" SummaryType="Sum" />
                 <dx:ASPxSummaryItem FieldName="water" ShowInGroupFooterColumn="مياه" SummaryType="Sum" />
                 <dx:ASPxSummaryItem FieldName="tnzemy" ShowInGroupFooterColumn="تنظيمي" SummaryType="Sum" />
                 <dx:ASPxSummaryItem FieldName="srf" ShowInGroupFooterColumn="صرف" SummaryType="Sum" />
                 <dx:ASPxSummaryItem FieldName="nkl" ShowInGroupFooterColumn="نقل" SummaryType="Sum" />
                 <dx:ASPxSummaryItem FieldName="MEdaria" ShowInGroupFooterColumn="مصاريف إدارية" SummaryType="Sum" />
                 <dx:ASPxSummaryItem FieldName="tax" ShowInGroupFooterColumn="ضريبه" SummaryType="Sum" />
                 <dx:ASPxSummaryItem FieldName="frok" ShowInGroupFooterColumn="فروق" SummaryType="Sum" />
                 <dx:ASPxSummaryItem FieldName="total" ShowInGroupFooterColumn="اجمالي" SummaryType="Sum" />
           </totalsummary>
        </dx:ASPxGridView>
        <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" SelectCommand="SELECT [IdKzna], [nam], [id], [dat], [UserName], [SecName], [MtrPrice], [Qunt], [water], [tnzemy], [srf], [nkl], [MEdaria], [tax], [frok], [total], [kindpaystring], [ordernum], [bankname], [datconvert] FROM [KznaKasView] ORDER BY [IdKzna]"></asp:SqlDataSource>
    <asp:Button ID="Button2" runat="server" Text="طباعة" OnClick="Button2_Click" />
        <dx:ASPxGridViewExporter ID="ASPxGridViewExporter1" runat="server" ReportFooter="{\rtf1\fbidis\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset178 Times New Roman;}{\f1\fnil\fcharset0 Times New Roman;}}
\viewkind4\uc1\pard\ltrpar\qr\f0\rtlch\fs20\par
\par
\'d1\'e6\'cc\'da \'e6\'e6\'cc\'cf \'e3\'d8\'c7\'c8\'de\'c7 \'e1\'e1\'de\'d3\'c7\'c6\'e3 \'e3\'e4 \'d1\'de\'e3                 \'c7\'e1\'ed \'d1\'de\'e3                            \'da\'e4 \'ed\'e6\'e3\lang3073             \lang1033\f1\ltrch\par
\par
\f0\rtlch\'c7\'e1\'e3\'dc\'c8\'e1\'dc\'db \'c7\'e1\'dc\'e3\'dc\'c8\'ed\'dc\'e4 \'c8\'dc\'c7\'e1\'dc\'df\'dc\'d4\'dc\'dd \'e6 \'de\'dc\'cf\'d1\'e5\lang3073                                          \lang1033\'e6\'d1\'cf \'e1\'ce\'d2\'ed\'e4\'c9 \'c7\'e1\'d4\'d1\'df\'c9 \'c8\'de\'d3\'ed\'e3\'c9 \'d1\'de\'e3\lang3073                                    \lang1033\'c8\'ca\'c7\'d1\'ed\'ce\f1\ltrch\par
\par
\f0\rtlch\'c7\'e1\'e3\'cd\'d5\'e1\lang3073                                        \lang1033\'c7\'e1\'e3\'d1\'c7\'cc\'da\lang3073                                          \lang1033\'d1\'c6\'ed\'d3 \'de\'d3\'e3 \'c7\'e1\'e3\'d1\'c7\'cc\'da\'c9\lang3073                                    \lang1033\'ed\'da\'ca\'e3\'cf \'e3\'cf\'ed\'d1 \'c7\'e1\'dd\'d1\'da\f1\ltrch\par
\par
\f0\rtlch\par
}
" ReportHeader="{\rtf1\fbidis\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset178 Times New Roman;}{\f1\fnil\fcharset0 Times New Roman;}}
\viewkind4\uc1\pard\ltrpar\qr\lang3073\f0\rtlch\fs20\'c7\'e1\'d4\'d1\'df\'c9 \'c7\'e1\'de\'c7\'c8\'d6\'c9 \'e1\'e3\'ed\'c7\'e5 \'c7\'e1\'d4\'d1\'c8 \'e6 \'c7\'e1\'d5\'d1\'dd \'c7\'e1\'d5\'cd\'ed\lang1033\f1\ltrch\par
\lang3073\f0\rtlch\'d4\'d1\'df\'c9 \'e3\'ed\'c7\'e5 \'c7\'e1\'d4\'d1\'c8 \'e6 \'c7\'e1\'d5\'d1\'dd \'c7\'e1\'d5\'cd\'ed \'c8\'e3\'d8\'d1\'e6\'cd\par
\'c5\'cf\'c7\'d1\'c9 \'c5\'ed\'d1\'c7\'cf\'c7\'ca \'e6 \'ca\'cd\'d5\'ed\'e1 \'db\'d1\'c8\par
\pard\ltrpar\lang1033\f1\ltrch\par
}
" RightToLeft="True"></dx:ASPxGridViewExporter>
         </div>
</asp:Content>
