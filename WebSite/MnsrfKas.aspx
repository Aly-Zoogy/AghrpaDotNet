<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="MnsrfKas.aspx.cs" Inherits="AGHRPA.MnsrfKas" %>

<%@ Register Assembly="DevExpress.Web.v19.1, Version=19.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
   
     
   <div dir="rtl">
      <div dir="ltr"><asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click" > &lt;&lt;=back</asp:LinkButton></div>
     <dx:ASPxGridView ID="ASPxGridView1" runat="server" AutoGenerateColumns="False" DataSourceID="SqlDataSource3" KeyFieldName="IdCopon" Theme="Office2010Silver" Caption="بيان بالمنصرف" Width="100%">
                                                    <SettingsPager AlwaysShowPager="True">
                                                    </SettingsPager>
                                                    <Settings ShowFilterRow="True" ShowGroupPanel="True" ShowFilterBar="Visible" ShowFilterRowMenu="True" ShowFooter="True"  />
                                                    <SettingsPopup>
                                                        <HeaderFilter MinHeight="140px">
                                                        </HeaderFilter>
                                                    </SettingsPopup>
                                                    <SettingsSearchPanel Visible="True" />
                                                    <EditFormLayoutProperties>
                                                        <SettingsItemCaptions HorizontalAlign="Center" />
                                                        <SettingsItemHelpTexts HorizontalAlign="Center" />
                                                    </EditFormLayoutProperties>
                                                    <Columns>
                                                        <dx:GridViewDataTextColumn FieldName="IdKzna" VisibleIndex="0" Caption="رقم الايصال" ShowInCustomizationForm="True" >
                                                        </dx:GridViewDataTextColumn>
              
                                                        <dx:GridViewDataTextColumn FieldName="IdCopon" ReadOnly="True" VisibleIndex="1" Caption="مسلسل البون" ShowInCustomizationForm="True">
                                                        </dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn FieldName="id" VisibleIndex="2" Caption="كود العميل" ShowInCustomizationForm="True" SortIndex="1" SortOrder="Ascending">
                                                        </dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn FieldName="nam" VisibleIndex="3" Caption="اسم العميل" ShowInCustomizationForm="True">
                                                        </dx:GridViewDataTextColumn>
                                                        
                                                        <dx:GridViewDataTextColumn FieldName="SecName" VisibleIndex="4" Caption="الفئة" ShowInCustomizationForm="True">
                                                        </dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn FieldName="prvblnc" VisibleIndex="5" Caption="رصيد سابق" ShowInCustomizationForm="True">
                                                        </dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn FieldName="qunt" VisibleIndex="6" Caption="المنصرف" ShowInCustomizationForm="True">
                                                        </dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn FieldName="crntblnc" VisibleIndex="7" Caption="رصيد حالي" ShowInCustomizationForm="True">
                                                        </dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn FieldName="DateHgz" VisibleIndex="8" Caption="تاريخ الحجز" ShowInCustomizationForm="True">
                                                        </dx:GridViewDataTextColumn>
                                                        
                                                        <dx:GridViewDataTextColumn FieldName="DateSrf" VisibleIndex="9" Caption="تاريخ تسجيل الصرف" ShowInCustomizationForm="True">
                                                            <PropertiesTextEdit DisplayFormatInEditMode="True">
                                                            </PropertiesTextEdit>
                                                        </dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn FieldName="DatSrf" VisibleIndex="10" Caption="تاريخ الصرف" ShowInCustomizationForm="True">
                                                        </dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn Caption="وقت الصرف" FieldName="tim_srf" VisibleIndex="11">
                                                             </dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn Caption="منفذ الصرف" FieldName="Mnfth" VisibleIndex="12">
                                                        </dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn Caption="رقم السيارة" VisibleIndex="13" FieldName="CarNum">
                                                        </dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn Caption="نوع النقل" VisibleIndex="14" FieldName="NklKind">
                                                        </dx:GridViewDataTextColumn>
                                                       
                                                    </Columns>
                                                    <TotalSummary>
                                                        <dx:ASPxSummaryItem FieldName="qunt" ShowInGroupFooterColumn="اجمالي المنصرف" SummaryType="Sum" />
                                                        <dx:ASPxSummaryItem FieldName="IdCopon" ShowInGroupFooterColumn="عدد البونات المنصرفة" SummaryType="Count" />
                                                    </TotalSummary>
                                                </dx:ASPxGridView>
                                               
                                                <asp:SqlDataSource ID="SqlDataSource3" runat="server" ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" SelectCommand="SELECT [IdKzna], [IdOp], [IdCopon], [id], [nam], [CatId], [SecId], [SecName], [prvblnc], [qunt], [crntblnc], format([DateHgz],'dd/MM/yyyy') as DateHgz, [DatSrf], format([DateSrf],'dd/MM/yyyy') as DateSrf, [DatSrf], [Mnfth], [NklKind], [CarNum],right(CONVERT(varchar,tim_srf ,100),7) as tim_srf, [review] FROM [CoponsHistoryView] order by [IdCounter],[IdKzna]"></asp:SqlDataSource>
       <dx:ASPxGridViewExporter ID="ASPxGridViewExporter1" runat="server" Landscape="True" ReportHeader="{\rtf1\fbidis\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset178 Times New Roman;}{\f1\fnil\fcharset0 Times New Roman;}}
\viewkind4\uc1\pard\ltrpar\qr\lang3073\f0\rtlch\fs20\'c7\'e1\'d4\'d1\'df\'c9 \'c7\'e1\'de\'c7\'c8\'d6\'c9 \'e1\'e3\'ed\'c7\'e5 \'c7\'e1\'d4\'d1\'c8 \'e6 \'c7\'e1\'d5\'d1\'dd \'c7\'e1\'d5\'cd\'ed\lang1033\f1\ltrch\par
\lang3073\f0\rtlch\'d4\'d1\'df\'c9 \'e3\'ed\'c7\'e5 \'c7\'e1\'d4\'d1\'c8 \'e6 \'c7\'e1\'d5\'d1\'dd \'c7\'e1\'d5\'cd\'ed \'c8\'e3\'d8\'d1\'e6\'cd\par
\'c5\'cf\'c7\'d1\'c9 \'c7\'e1\'e3\'e4\'c7\'dd\'d0\par
\par
\par
\lang1033\f1\ltrch\par
}
" RightToLeft="True" PaperKind="A4">
           <Styles>
               <Preview Wrap="True">
               </Preview>
           </Styles>
       </dx:ASPxGridViewExporter>
       <asp:Button ID="Button1" runat="server" Text="طباعة" OnClick="Button1_Click" />
         </div>                                       

</asp:Content>
