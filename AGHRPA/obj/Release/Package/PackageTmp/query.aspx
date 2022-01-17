<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="query.aspx.cs" Inherits="AGHRPA.query" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .style4
        {
            width: 789px;
            height: 25px;
        }
        .style6
        {
            width: 100%;
        }
        .style7
        {
            font-size: medium;
        }
        .style9
        {
            width: 240px;
            
        </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script language="javascript" type="text/javascript">
     function CallPrint(strid) {
         //  document.all("Panel5").style.display = 'inline';
         // document.ElementById(strid).style.visibility = "visible";  
         var prtContent = document.getElementById(strid);

         var WinPrint = window.open('', '', 'letf=0,top=0,width=1,height=1,toolbar=0,scrollbars=0,status=0');

         WinPrint.document.write(prtContent.innerHTML);
         WinPrint.document.close();
         WinPrint.focus();
         WinPrint.print();
         WinPrint.close();
         prtContent.innerHTML = strOldOne;
     }

</script>
   <script language="javascript" type="text/javascript">
       window.location.hash = "no-back-button";
       window.location.hash = "Again-No-back-button"; //again because google chrome don't insert first hash into history
       window.onhashchange = function () { window.location.hash = "no-back-button"; }
</script>
    <table align="center"  dir="rtl" width="100%">
        <tr>
            <td align="center" bgcolor="#DFDFDF">
                    <asp:Label ID="Label9" runat="server" 
                        Text="Label" Visible="False"></asp:Label>
                    <asp:Label ID="Label10" runat="server" Text="Label" Visible="False"></asp:Label>
                    <asp:Label ID="Label11" runat="server" Text="Label" Visible="False"></asp:Label>
                    <asp:Label ID="Label7" runat="server" 
                        style="font-size: x-large" 
                        Text="رقابة على المنصرف"></asp:Label>
                </td>
        </tr></table>
        <table align="center"  dir="rtl" width="789px">
        <tr>
            <td>
                <asp:Panel ID="Panel1" runat="server" BackColor="#DFDFDF" 
                    GroupingText="نـوع العـمـيـل" Width="100%">
                    <table align="center"   width="100%">
       <tr>
            <td class="style9" colspan="3">
                <table align="center" class="style17" dir="rtl">
                    <tr>
                        <td>
                            كارتة</td>
                        <td>
                            <asp:TextBox ID="TextBox7" runat="server" Height="30px"></asp:TextBox>
                            <asp:Button ID="Button2" runat="server" Text="..." Height="30px" 
                                onclick="Button2_Click" CausesValidation="False" /><br />
                        </td>
                        <td>
                            إشتراك</td>
                        <td>
                            <asp:TextBox ID="TextBox8" runat="server" Height="30px"></asp:TextBox>
                            <asp:Button ID="Button3" runat="server" Text="..." Height="30px" 
                                onclick="Button3_Click" CausesValidation="False" /><br />
                        </td>
                        <td>
                            رقم قومي</td>
                        <td>
                            <asp:TextBox ID="TextBox9" runat="server" Height="30px"></asp:TextBox>
                            <asp:Button ID="Button4" runat="server" Text="..." Height="30px" 
                                onclick="Button4_Click" ValidationGroup="g1" /><br />
                        </td>
                    </tr>
                </table>
                </asp:Panel>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Panel ID="Panel2" runat="server" BackColor="#DFDFDF" 
                    GroupingText="بيانات العميل" Width="100%">
                    <table align="center" width="100%" dir="rtl">
                        <tr>
                            <td>
                                الاسـم </td>
                            <td>
                                <asp:TextBox ID="TextBox10" runat="server" Height="30px" Width="200px" 
                                    ReadOnly="True"></asp:TextBox>
                            </td>
                            <td>
                                المنطقة</td>
                            <td>
                                <asp:TextBox ID="TextBox14" runat="server" Height="30px" Width="200px" 
                                    ReadOnly="True"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                العنوان</td>
                            <td colspan="3">
                                <asp:TextBox ID="TextBox11" runat="server" Height="30px" Width="608px" 
                                    ReadOnly="True"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" 
                                    ControlToValidate="TextBox11" ErrorMessage="أدخل العنوان" ForeColor="#CC0000" 
                                    ValidationGroup="g2"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                محمول</td>
                            <td>
                                <asp:TextBox ID="TextBox12" runat="server" Height="30px" Width="200px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
                                    ControlToValidate="TextBox12" ErrorMessage="أدخل رقم المحمول" 
                                    ForeColor="#CC0000" ValidationGroup="g2"></asp:RequiredFieldValidator>
                            </td>
                            <td>
                                مــنـــزل</td>
                            <td>
                                <asp:TextBox ID="TextBox13" runat="server" Height="30px" Width="200px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                حمـولة</td>
                            <td>
                                <asp:TextBox ID="TextBox1" runat="server" Height="30px" Width="200px" 
                                    ReadOnly="True">10</asp:TextBox>
                                &nbsp;<span class="style7">طن</span>&nbsp;
                            </td>
                            <td>
                                غــــراب</td>
                            <td>
                                <asp:DropDownList ID="DropDownList2" runat="server" Height="30px" Width="200px" 
                                    DataMember="DefaultView" DataSourceID="SqlDataSource1" DataTextField="korn" 
                                    DataValueField="id" AppendDataBoundItems="True" CausesValidation="True" >
                                </asp:DropDownList>
                                <asp:CompareValidator ID="CompareValidator1" runat="server" 
                                    ControlToValidate="DropDownList2" ErrorMessage="اختر الغراب" 
                                    ForeColor="#CC0000" ValueToCompare="اختر الغراب" 
                                    ValidationGroup="g2" Operator="NotEqual"></asp:CompareValidator>
                                <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" 
                                    SelectCommand="SELECT [id], [korn] FROM [kor] ORDER BY [id]" 
                                    onselecting="SqlDataSource1_Selecting">
                                </asp:SqlDataSource>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;</td>
                            <td>
                                <asp:Label ID="Label12" runat="server" Font-Size="X-Large" ForeColor="#CC0000" 
                                    Text="Label" Visible="False"></asp:Label>
                                <asp:Label ID="Label13" runat="server" Text="Label" Visible="False"></asp:Label>
                                
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" 
                                    ControlToValidate="TextBox9" ErrorMessage="رقم قومي غير صحيح" 
                                    ForeColor="#CC0000" ValidationExpression="\d{14}" ValidationGroup="g1"></asp:RegularExpressionValidator>
                                
                            </td>
                            <td>
                                <asp:Label ID="Label14" runat="server" Text="Label" Visible="False"></asp:Label>
                            </td>
                            <td align="center">
                                <asp:Button ID="Button1" runat="server" Text="إرســــال" 
                                    onclick="Button1_Click" Enabled="False" ValidationGroup="g2" 
                                    Height="30px" Visible="False" />
                            </td>
                        </tr>
                    </table>
                    
                </asp:Panel>
            </td>
        </tr>
        <tr>
            <td style="text-align: right">
                <asp:Panel ID="Panel3" runat="server" BackColor="#DFDFDF" 
                    GroupingText="ايصالات لم يتم استلامها" Width="100%">
                    <table align="right" class="style6" dir="rtl">
                        <tr>
                            <td>
                                <asp:GridView ID="GridView1" runat="server" 
                BorderColor="#999999" BorderStyle="None" BorderWidth="1px" CellPadding="3" 
                                                    GridLines="Vertical" AutoGenerateColumns="False">
               <AlternatingRowStyle BackColor="#DCDCDC" />
                                                    <Columns>
                                                        <asp:BoundField DataField="nam" HeaderText="الاسم" />
                                                        <asp:BoundField DataField="dat_hgz" HeaderText="تاريخ الحجز" />
                                                        <asp:BoundField DataField="qunt" HeaderText="الحمولة" />
                                                        <asp:BoundField DataField="ghrpt" HeaderText="الغراب" />
                                    </Columns>
                                                    <FooterStyle BackColor="#CCCCCC" ForeColor="Black" />
                                                    <HeaderStyle BackColor="#B0B0AF" Font-Bold="True" ForeColor="White" />
                                                    <PagerStyle BackColor="#999999" ForeColor="Black" 
                                        HorizontalAlign="Center" BorderColor="White" />
                                                    <RowStyle BackColor="#EEEEEE" ForeColor="Black" />
                                                    <SelectedRowStyle BackColor="#008A8C" Font-Bold="True" 
                                        ForeColor="White" BorderColor="White" />
                                                    <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                                    <SortedAscendingHeaderStyle BackColor="#0000A9" />
                                                    <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                                    <SortedDescendingHeaderStyle BackColor="#000065" />
                </asp:GridView>
                </td>
                        </tr>
                    </table>
                </asp:Panel>
                
            </td>
        </tr>
        <tr>
            <td>
                <asp:Panel ID="Panel4" runat="server" BackColor="#DFDFDF" 
                    GroupingText="ايصالات تم استلامها" Width="100%">
                    <table align="right" class="style6" dir="rtl">
                        <tr>
                            <td>
                                <asp:GridView ID="GridView2" runat="server" 
                BorderColor="#999999" BorderStyle="None" BorderWidth="1px" CellPadding="3" 
                                                    GridLines="Vertical" AutoGenerateColumns="False">
               <AlternatingRowStyle BackColor="#DCDCDC" />
                                                    <Columns>
                                                        <asp:BoundField DataField="nam" HeaderText="الاسم" />
                                                        <asp:BoundField DataField="dat_hgz" HeaderText="تاريخ الحجز" />
                                                        <asp:BoundField DataField="qunt" HeaderText="الحمولة" />
                                                        <asp:BoundField DataField="ghrpt" HeaderText="الغراب" />
                                                        <asp:BoundField DataField="dat_endtw" HeaderText="تاريخ الإستلام" />
                                    </Columns>
                                                    <FooterStyle BackColor="#CCCCCC" ForeColor="Black" />
                                                    <HeaderStyle BackColor="#B0B0AF" Font-Bold="True" ForeColor="White" />
                                                    <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                                                    <RowStyle BackColor="#EEEEEE" ForeColor="Black" />
                                                    <SelectedRowStyle BackColor="#008A8C" Font-Bold="True" ForeColor="White" />
                                                    <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                                    <SortedAscendingHeaderStyle BackColor="#0000A9" />
                                                    <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                                    <SortedDescendingHeaderStyle BackColor="#000065" />
                </asp:GridView>
                                </td>
                        </tr>
                    </table>
                </asp:Panel>
            </td>
        </tr>
        <tr>
        <td>
            <asp:Panel ID="Panel5" runat="server" BackColor="#DFDFDF" 
                    GroupingText="تقرير  بيومية الخزينة عن يوم" Width="100%">
               <table align="center" width="100%" dir="rtl">
                        <tr>
                            
                            <td width="250">
                                <asp:TextBox ID="TextBox15" runat="server" Height="30px" 
                                    ontextchanged="TextBox15_TextChanged" Width="200px"></asp:TextBox>
                                <asp:Button ID="Button5" runat="server" Height="30px" onclick="Button5_Click" 
                                    Text="طباعة تقرير" Width="70px" />
                            </td>
                            <td width="250">
                                &nbsp;</td>
                            <td>
                                <asp:Label ID="Label15" runat="server" Text="Label" Visible="False"></asp:Label>
                               
                            </td>
                            </tr>
                            </table>
            </asp:Panel>
            </td>
        </tr>
        <tr><td>
   
     <asp:Panel ID="Panel6" runat="server" >
      
     
      </asp:Panel>
           
          <div id="dv3" style="display:none" align="left"  >
        <table  id="t1"  dir="rtl"  width="290" style="font-size: small" >
            <tr >
                <td >
                    الشركة القابضة لمياه الشرب و الصرف الصحي</td>
                <td colspan="2" rowspan="2" style="text-align: left" >
                    &nbsp;</td>
            </tr>
            <tr>
                <td >
                    شركة مياه الشرب و الصرف الصحي بمطروح</td>
            </tr>
            <tr >
                <td >
                    فرع مطروح</td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
           
            
            <tr >
                <td style="text-align: right" >
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; ايصال سداد نقدية&nbsp; </td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
              <tr >
                <td style="text-align: right" >
                  </td>
                <td >
                    قرش</td>
                <td >
                    جنيه</td>
            </tr>
             <tr >
                <td style="text-align: right" >
                  </td>
                <td >
                    00</td>
                <td >
                    50</td>
            </tr>
            <tr >
                <td style="text-align: center" >
                    رقم<asp:Label ID="lblnum" runat="server" Text=""></asp:Label>
                    
                </td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
            <tr >
                <td >
                    وصل من السيد/<asp:Label ID="lblname" runat="server" 
                        Text=""></asp:Label>
                    
                </td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
            <tr >
                <td >
                    مبلغ و قدره/خمسون جنيها</td>
                <td >
                    </td>
                <td >
                    </td>
            </tr>
            <tr >
                <td >
                    قيمة/حمولة 10طن مياه</td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
            <tr >
                <td >
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; ختم الفرع<br /> </td>
                <td style="text-align: left" colspan="2">
                    امين الخزنة<br /> </td>
            </tr>
            <tr >
                <td >
                    <br /> </td>
                <td style="text-align: left" colspan="2" >
                    <br /> </td>
            </tr>
            <tr><td >تحريرا في
                <asp:Label ID="lbldate" runat="server" Text=""></asp:Label>
                
                </td><td></td><td></td>
            </tr>
            <tr >
                <td style="text-align: right" >
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; صورة للخزينة</td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
            <tr>
                <td colspan="3" style="text-align:center " >
                    ------------------------------------</td>
            </tr>
        </table>
        <table  id="Table1"  dir="rtl"  width="290" style="font-size: small">
            <tr >
                <td  align="center">
                     الشركة القابضة لمياه الشرب و الصرف الصحي</td>
                <td colspan="2"  >
                    &nbsp;</td>
            </tr>
            <tr>
                <td style="text-align: right" >
                    شركة مياه الشرب و الصرف الصحي بمطروح</td>
                     <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
            <tr >
                <td align="center">
                    فرع مطروح</td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
           
            
            <tr >
                <td  align="center" >
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; ايصال سداد نقدية&nbsp; </td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
              <tr >
                <td style="text-align: right" >
                  </td>
                <td >
                    قرش</td>
                <td >
                    جنيه</td>
            </tr>
             <tr >
                <td style="text-align: right" >
                  </td>
                <td >
                    00</td>
                <td >
                    50</td>
            </tr>
            <tr >
                <td  align="center"  >
                    رقم<asp:Label ID="lblnum2" runat="server" Text=""></asp:Label>
                    
                </td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
            <tr >
                <td align="center">
                  &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&   وصل من السيد/<asp:Label ID="lblname2" runat="server" 
                        Text=""></asp:Label>
                    
                </td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
            <tr >
                <td align="center">
                    مبلغ و قدره/خمسون جنيها</td>
                <td >
                    </td>
                <td >
                    </td>
            </tr>
            <tr >
                <td align="center">
                    قيمة/حمولة 10طن مياه</td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
            <tr >
                <td >
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; ختم الفرع<br /> </td>
                <td style="text-align: left" colspan="2">
                    امين الخزنة<br /> </td>
            </tr>
            <tr >
                <td >
                    <br /> </td>
                <td style="text-align: left" colspan="2" >
                    <br /> </td>
            </tr>
            <tr><td align="center" >تحريرا في
                <asp:Label ID="lbldate2" runat="server" Text=""></asp:Label>
                
                </td><td></td><td></td>
            </tr>
    
                
            
            <tr >
                <td style="text-align:center" >
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; صورة تسلم للسائق</td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
            <tr>
                <td style="text-align:center" colspan="3">
                يمنع منعا باتا استلام أي مبالغ نقديه من المواطن<br /> للشكوي الإتصال برقم  0464943897
                </td>
            </tr>
            <tr>
                <td style="text-align:center" colspan="3" >
                 <p>------------------------------------</p>   </td>
            </tr>
        </table>
      
       
       </div>
           <div id="dv4" style="display:none">
        <table  id="Table3"  dir="rtl" width="260" style="font-size: small">
            <tr >
                <td >
                    الشركة القابضة لمياه الشرب و الصرف الصحي</td>
                <td colspan="2" rowspan="2" style="text-align: left" >
                    &nbsp;</td>
            </tr>
            <tr>
                <td >
                    شركة مياه الشرب و الصرف الصحي بمطروح</td>
            </tr>
            <tr >
                <td >
                    فرع مطروح</td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
           
            
            <tr >
                <td style="text-align: right" >
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; ايصال سداد نقدية&nbsp; </td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
              <tr >
                <td style="text-align: right" >
                  </td>
                <td >
                    قرش</td>
                <td >
                    جنيه</td>
            </tr>
             <tr >
                <td style="text-align: right" >
                  </td>
                <td >
                    50</td>
                <td >
                    35</td>
            </tr>
            <tr >
                <td style="text-align: center" >
                    رقم<asp:Label ID="lblnum125" runat="server" Text=""></asp:Label>
                    
                </td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
            <tr >
                <td >
                    وصل من السيد/<asp:Label ID="lblname125" runat="server"></asp:Label>
                    
                </td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
            <tr >
                <td colspan="3" >
                    مبلغ و قدره/خمس و ثلاثون جنيه و خمسون قرشا</td>
            </tr>
            <tr >
                <td >
                    قيمة/حمولة 25طن مياه</td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
            <tr >
                <td >
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; ختم الفرع<br /> </td>
                <td style="text-align: left" colspan="2">
                    امين الخزنة<br /> </td>
            </tr>
            <tr >
                <td >
                    <br /> </td>
                <td style="text-align: left" colspan="2" >
                    <br /> </td>
            </tr>
            <tr><td >تحريرا في
                <asp:Label ID="lbldate125" runat="server"></asp:Label>
                
                </td><td></td><td></td>
            </tr>
            <tr >
                <td style="text-align: right" >
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; صورة للخزينة</td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
            <tr>
                <td style="text-align:center" colspan="3" >
                    ------------------------------------</td>
            </tr>
        </table>
        <table  id="Table4"  dir="rtl" width="260" style="font-size: small">
            <tr >
                <td >
                    الشركة القابضة لمياه الشرب و الصرف الصحي</td>
                <td colspan="2" rowspan="2" style="text-align: left" >
                    &nbsp;</td>
            </tr>
            <tr>
                <td >
                    شركة مياه الشرب و الصرف الصحي بمطروح</td>
            </tr>
            <tr >
                <td >
                    فرع مطروح</td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
           
            
            <tr >
                <td style="text-align: right" >
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; ايصال سداد نقدية&nbsp; </td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
              <tr >
                <td style="text-align: right" >
                  </td>
                <td >
                    قرش</td>
                <td >
                    جنيه</td>
            </tr>
             <tr >
                <td style="text-align: right" >
                  </td>
                <td >
                    50</td>
                <td >
                    35</td>
            </tr>
            <tr >
                <td style="text-align: center" >
                    رقم<asp:Label ID="lblnum225" runat="server"></asp:Label>
                    
                </td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
            <tr >
                <td >
                    وصل من السيد/<asp:Label ID="lblname225" runat="server"></asp:Label>
                    
                </td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
            <tr >
                <td colspan="3" >
                    مبلغ و قدره/خمس و ثلاثون جنيه و خمسون قرشا</td>
            </tr>
            <tr >
                <td >
                    قيمة/حمولة 25طن مياه</td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
            <tr >
                <td >
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; ختم الفرع<br /> </td>
                <td style="text-align: left" colspan="2">
                    امين الخزنة<br /> </td>
            </tr>
            <tr >
                <td >
                    <br /> </td>
                <td style="text-align: left" colspan="2" >
                    <br /> </td>
            </tr>
            <tr><td >تحريرا في
                <asp:Label ID="lbldate225" runat="server"></asp:Label>
                
                </td><td></td><td></td>
            </tr>
            <tr >
                <td style="text-align: right" >
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; صورة للمواطن</td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
            <tr>
                <td style="text-align:center" colspan="3" >
                    ------------------------------------</td>
            </tr>
        </table>
        <table  id="Table5"  dir="rtl" width="260" style="font-size: small">
            <tr >
                <td >
                    الشركة القابضة لمياه الشرب و الصرف الصحي</td>
                <td colspan="2" rowspan="2" style="text-align: left" >
                    &nbsp;</td>
            </tr>
            <tr>
                <td >
                    شركة مياه الشرب و الصرف الصحي بمطروح</td>
            </tr>
            <tr >
                <td >
                    فرع مطروح</td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
           
            
            <tr >
                <td style="text-align: right" >
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; ايصال سداد نقدية&nbsp; </td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
              <tr >
                <td style="text-align: right" >
                  </td>
                <td >
                    قرش</td>
                <td >
                    جنيه</td>
            </tr>
             <tr >
                <td style="text-align: right" >
                  </td>
                <td >
                    50</td>
                <td >
                    35</td>
            </tr>
            <tr >
                <td style="text-align: center" >
                    رقم<asp:Label ID="lblnum325" runat="server"></asp:Label>
                    
                </td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
            <tr >
                <td >
                    وصل من السيد/<asp:Label ID="lblname325" runat="server"></asp:Label>
                    
                </td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
            <tr >
                <td colspan="3" >
                    مبلغ و قدره/خمس و ثلاثون جنيه و خمسون قرشا</td>
            </tr>
            <tr >
                <td >
                    قيمة/حمولة 25طن مياه</td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
            <tr >
                <td >
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; ختم الفرع<br /> </td>
                <td style="text-align: left" colspan="2">
                    امين الخزنة<br /> </td>
            </tr>
            <tr >
                <td >
                    <br /> </td>
                <td style="text-align: left" colspan="2" >
                    <br /> </td>
            </tr>
            <tr><td >تحريرا في
                <asp:Label ID="lbldate325" runat="server"></asp:Label>
                
                </td><td></td><td></td>
            </tr>
            <tr >
                <td style="text-align: right" >
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; صورة تعطي للسائق</td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
            <tr>
                <td style="text-align:center" colspan="3" >
                    </td>
            </tr>
        </table>
           
           </div>

 <asp:Label ID="lblprnt" runat="server" Text="print"   style="display:none"></asp:Label>
        </td></tr>


        <tr>
            <td>
                <img alt="" class="style4" src="img/down%20agreba.jpg" /></td>
        </tr>
    </table>
</asp:Content>
