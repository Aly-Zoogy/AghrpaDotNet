<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="KznaKasRepNotN.aspx.cs" Inherits="AGHRPA.KznaKasRepNotN" %>
<%@ Register Assembly="DevExpress.Web.v19.1, Version=19.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div dir="rtl">
   <div dir="ltr">
          <asp:TextBox ID="TextBox1" runat="server" Visible="False"></asp:TextBox><asp:Button ID="Button1" runat="server" Text="عرض"  Visible="False" OnClick="Button1_Click" />
        <asp:TextBox ID="TextBox2" runat="server" Visible="False"></asp:TextBox>
        <asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click"> &lt;&lt;=back</asp:LinkButton>

   </div>
      <dx:ASPxGridView ID="ASPxGridView1" runat="server"  Width="100%" AutoGenerateColumns="False" DataSourceID="SqlDataSource1" EnableTheming="True" KeyFieldName="IdKzna" Theme="Office2010Silver">
          <Settings ShowFilterBar="Visible" ShowFilterRow="True" ShowFooter="True" ShowGroupPanel="True" ShowHeaderFilterButton="True" ShowPreview="True" ShowTitlePanel="True" />
<SettingsPopup>
<HeaderFilter MinHeight="140px"></HeaderFilter>
</SettingsPopup>
          <SettingsSearchPanel Visible="True" />
          <Columns>
              <dx:GridViewCommandColumn ShowClearFilterButton="True" VisibleIndex="0">
              </dx:GridViewCommandColumn>
              <dx:GridViewDataTextColumn FieldName="IdKzna" ReadOnly="True" VisibleIndex="1" Caption="رقم القسيمة">
              </dx:GridViewDataTextColumn>
              <dx:GridViewDataTextColumn FieldName="nam" VisibleIndex="2" Caption="الاســـــــم">
              </dx:GridViewDataTextColumn>
              <dx:GridViewDataTextColumn FieldName="SecName" VisibleIndex="3" Caption="الفئة">
              </dx:GridViewDataTextColumn>
              <dx:GridViewDataTextColumn FieldName="MtrPrice" VisibleIndex="4" Caption="سعر المتر">
              </dx:GridViewDataTextColumn>
              <dx:GridViewDataTextColumn FieldName="Qunt" VisibleIndex="5" Caption="عدد الامتار">
              </dx:GridViewDataTextColumn>
              <dx:GridViewDataTextColumn FieldName="water" VisibleIndex="6" Caption="مياه">
              </dx:GridViewDataTextColumn>
              <dx:GridViewDataTextColumn FieldName="tnzemy" VisibleIndex="7" Caption="تنظيمي">
              </dx:GridViewDataTextColumn>
              <dx:GridViewDataTextColumn FieldName="srf" VisibleIndex="8" Caption="صرف">
              </dx:GridViewDataTextColumn>
              <dx:GridViewDataTextColumn FieldName="nkl" VisibleIndex="9" Caption="نقل">
              </dx:GridViewDataTextColumn>
              <dx:GridViewDataTextColumn FieldName="MEdaria" VisibleIndex="10" Caption="م إدارية">
              </dx:GridViewDataTextColumn>
              <dx:GridViewDataTextColumn FieldName="tax" VisibleIndex="11" Caption="ضريبة">
              </dx:GridViewDataTextColumn>
              <dx:GridViewDataTextColumn FieldName="frok" VisibleIndex="12" Caption="فروق">
              </dx:GridViewDataTextColumn>
              <dx:GridViewDataTextColumn FieldName="total" VisibleIndex="13" Caption="إجمالى">
              </dx:GridViewDataTextColumn>
              <dx:GridViewDataTextColumn FieldName="kindpaynum" VisibleIndex="14" Caption="كود نوع الدفع"> </dx:GridViewDataTextColumn>
              <dx:GridViewDataTextColumn FieldName="kindpaystring" VisibleIndex="15" Caption="نوع الدفع"> </dx:GridViewDataTextColumn>
              
              <dx:GridViewDataTextColumn FieldName="ordernum" VisibleIndex="16" Caption="رقم أمر الدفع/الشيك">
              </dx:GridViewDataTextColumn>
              <dx:GridViewDataTextColumn FieldName="datconvert" VisibleIndex="17" Caption="تاريخ">
              </dx:GridViewDataTextColumn>
              <dx:GridViewDataTextColumn FieldName="bankname" VisibleIndex="17" Caption="بنك">
              </dx:GridViewDataTextColumn>
          </Columns>
          <TotalSummary>
              <dx:ASPxSummaryItem FieldName="IdKzna" SummaryType="Count" />
              <dx:ASPxSummaryItem FieldName="frok" SummaryType="Sum" />
              <dx:ASPxSummaryItem FieldName="MEdaria" SummaryType="Sum" />
              <dx:ASPxSummaryItem FieldName="nkl" SummaryType="Sum" />
              <dx:ASPxSummaryItem FieldName="Qunt" SummaryType="Sum" />
              <dx:ASPxSummaryItem FieldName="srf" SummaryType="Sum" />
              <dx:ASPxSummaryItem FieldName="tax" SummaryType="Sum" />
              <dx:ASPxSummaryItem FieldName="tnzemy" SummaryType="Sum" />
              <dx:ASPxSummaryItem FieldName="total" SummaryType="Sum" />
              <dx:ASPxSummaryItem FieldName="water" SummaryType="Sum" />
          </TotalSummary>
      </dx:ASPxGridView>
    
      <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" SelectCommand="SELECT [IdKzna], [nam], [SecName], [MtrPrice], [Qunt], [water], [tnzemy], [srf], [nkl], [MEdaria], [tax], [frok], [total],[kindpaystring],[kindpaynum],[ordernum],[datconvert],[bankname] FROM [KznaKasView] WHERE (([dat] = @dat) AND ([UserName] = @UserName)) AND ([kindpaynum] != 1) ORDER BY [IdKzna]">
          <SelectParameters>
              <asp:ControlParameter ControlID="TextBox1" Name="dat" PropertyName="Text" Type="String" />
              <asp:ControlParameter ControlID="TextBox2" Name="UserName" PropertyName="Text" Type="String" />
          </SelectParameters>
      </asp:SqlDataSource>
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
        ++</div>
</asp:Content>
