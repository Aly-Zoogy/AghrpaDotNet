<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="KznaKas.aspx.cs" Inherits="AGHRPA.KznaKas" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
          .style1
        {
            width: 1000px;
        }
        .style2
        {
            width: 100%;
        }
        .style3
        {
            font-size: large;
            width: 373px;
        }
        .style4
        {
            width: 63px;
        }
        .style5
        {
            width: 154px;
        }
        .style6
        {
            width: 228px;
        }
        .style7
        {
        }
        .style8
        {
            width: 373px;
        }
        .style9
        {
            width: 228px;
            font-weight: bold;
        }
        .style13
        {
            width: 370px;
        }
        .style14
        {
            width: 154px;
            height: 26px;
        }
        .style15
        {
            width: 369px;
            height: 26px;
        }
        .style16
        {
            width: 228px;
            height: 26px;
        }
        .style17
        {
            height: 26px;
        }
        .style18
        {
        }
        .style19
        {
            width: 292px;
        }
        .style20
        {
        }
        .style21
        {
            width: 361px;
        }
        .style22
        {
            width: 271px;
        }
        .style24
        {
            font-size: large;
            width: 327px;
        }
        .style25
        {
            width: 327px;
        }
        .style26
        {
            width: 35px;
        }
        .style27
        {
            width: 370px;
            height: 24px;
        }
        .style28
        {
            width: 327px;
            height: 24px;
        }
        .style29
        {
            width: 35px;
            height: 24px;
        }
        .style30
        {
            width: 63px;
            height: 24px;
        }
        .style31
        {
            width: 370px;
            height: 37px;
        }
        .style32
        {
            width: 373px;
            height: 37px;
        }
        .style33
        {
            height: 43px;
        }
        .style34
        {
            width: 63px;
            height: 43px;
        }
        .style35
        {
            height: 37px;
        }
        .style36
        {
            width: 63px;
            height: 37px;
        }
         .style300
        {
            width: 768px;
        }
       
        .auto-style1 {
            font-size: x-large;
        }
       
        .auto-style2 {
            height: 19px;
        }
       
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

            function CallPrintn(n) {
                //  document.all("Panel5").style.display = 'inline';
                // document.ElementById(strid).style.visibility = "visible";  
                for (var i = 1; i <= n; i++) {
                    var prtContent = document.getElementById("prnt"+i);

                    var WinPrint = window.open('', '', 'letf=0,top=0,width=1,height=1,toolbar=0,scrollbars=0,status=0');

                    WinPrint.document.write(prtContent.innerHTML);
                    WinPrint.document.close();
                    WinPrint.focus();
                    WinPrint.print();
                    WinPrint.close();
                   //prtContent.innerHTML = strOldOne;
                   // alert(i);
                }
            }

</script>
    <script language="javascript" type="text/javascript">
       window.location.hash = "no-back-button";
       window.location.hash = "Again-No-back-button"; //again because google chrome don't insert first hash into history
       window.onhashchange = function () { window.location.hash = "no-back-button"; }
</script>

      <table class="style300"  dir="rtl">
          <tr><td colspan="2" align="center" class="auto-style1" bgcolor="#DFDFDF">
              <asp:Label ID="Label8" runat="server" style="font-size: x-large" Text="خـــــزيــــنـــــــة الـنـقـل الــخــــــاص"></asp:Label>
             
              
                  <asp:LinkButton ID="LinkButton1" runat="server"  Font-Size="Medium" OnClick="LinkButton1_Click"  >أهالي</asp:LinkButton> </td>
          </tr>
      <tr bgcolor="#DFDFDF">
          <td width="15%" valign="top">

              <asp:ListBox ID="ListBox1" runat="server" AutoPostBack="True" 
                                     
                                    EnableViewState="False" Height="294px" 
                                     style="margin-top: 0px" 
                                    Width="130px"></asp:ListBox>
          </td>
          <td width="85%" align="center">
                    <asp:Panel ID="Panel3" runat="server" BackColor="#DFDFDF">
    <table align="center" class="style3" dir="rtl">
        <tr>
            <td  width="15%">
                <asp:Label ID="Label6" runat="server" Text="رقم الطلب"></asp:Label>
            </td>
            <td  class="auto-style2">
                
                        <asp:TextBox ID="txtidop" runat="server" CssClass="style4" Height="30px" 
                            Width="105px" ></asp:TextBox>
                    
                        <asp:Button ID="Button8" runat="server" Height="32px"  Text="..." OnClick="Button8_Click" ValidationGroup="g2"  />
                    
                        <asp:TextBox ID="txtidop0" runat="server" CssClass="style4" Height="30px" Visible="False" Width="50px" ValidationGroup="btn11"></asp:TextBox>
                    
                        
                    
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ControlToValidate="txtidop" ErrorMessage="ادخل رقم الطلب" Font-Bold="True" ForeColor="Red" ValidationGroup="g2"></asp:RequiredFieldValidator>
                    
                        
                    
            </td>
             <td class="style4"  width="15%">
                 كود العميل</td>
            <td width="35%">
                <asp:TextBox ID="txtid" runat="server" Width="105px" Height="30px" 
                    CssClass="style4" ReadOnly="True"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="style4" width="15%">
                <asp:Label ID="Label7" runat="server" Text="الاســــــم"></asp:Label>
            </td>
            <td width="35%">
                <asp:TextBox ID="txtrname" runat="server" Height="30px" 
                    CssClass="style4" Width="240px" ReadOnly="True"></asp:TextBox>
            </td>
             <td class="style4"  width="15%">
                 نـوع النشـــاط</td>
            <td width="35%">
                <asp:TextBox ID="txtrcat" runat="server" Width="240px" Height="30px" 
                    CssClass="style4" ReadOnly="True"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td  width="25%">
                العنــــوان</td>
            <td  class="auto-style2">
                <asp:TextBox ID="txtradrs" runat="server" Width="240px" Height="30px" 
                    CssClass="style4" ReadOnly="True"></asp:TextBox>
            </td>
             <td class="style4"  width="15%">
                 حالة الصـرف</td>
            <td width="35%">
                <asp:TextBox ID="txtrsrf" runat="server" Width="240px" Height="30px" 
                    CssClass="style4" ReadOnly="True"></asp:TextBox>
            </td>
        </tr>
       
     
           <tr>
            <td class="style4" width="25%">
                الكــــردون</td>
            <td class="style4">
                
                <asp:TextBox ID="txtkrdon" runat="server" Height="30px" Width="240px" 
                    CssClass="style4" ReadOnly="True"></asp:TextBox>
                
            </td>
            <td class="style4" width="25%">
                المـســـافـة</td>
               <td width="25%">
                   <asp:TextBox ID="txtdstnc" runat="server" CssClass="style4" Height="30px" Width="105px" ReadOnly="True"></asp:TextBox>
               </td>
        </tr>
           <tr>
            <td class="style4" width="25%">
                نـــقــــــل</td>
            <td class="style4">
                
                <asp:TextBox ID="txtnkl" runat="server" CssClass="style4" Height="30px" Width="240px" ReadOnly="True"></asp:TextBox>
                
            </td>
            <td class="style4" width="25%">
                تــا ريــــخ</td>
               <td width="25%">
                   <asp:TextBox ID="txtrdat" runat="server" CssClass="style4" Height="30px" Width="105px" ValidationGroup="btn11"></asp:TextBox>
               </td>
        </tr>
        
          
      
        <tr>
             <td width="25%">
            <td align="right" colspan="3" valign="bottom">
                <asp:GridView ID="grdrcvd" runat="server" BackColor="White" 
                                                    BorderColor="#999999" BorderStyle="None" BorderWidth="1px" CellPadding="3" 
                                                    GridLines="Vertical" AutoGenerateColumns="False" DataKeyNames="idnt" DataSourceID="SqlDataSource1" Width="40%" 
                                                     >
                                                    <AlternatingRowStyle BackColor="#DCDCDC" />
                                                    <Columns>
                                                        <asp:BoundField DataField="idnt" HeaderText="" SortExpression="idnt" Visible="False" />
                                                        <asp:BoundField DataField="qunt" HeaderText="الحمولة" SortExpression="qunt" />
                                                        <asp:BoundField DataField="num" HeaderText="العدد" SortExpression="num" />
                                                        
                                              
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
                
                <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" SelectCommand="SELECT [idnt], [qunt], [num] FROM [QuntRsrvd] WHERE ([idop] = @idop) ORDER BY [idnt]"
                   
                    >
                    
                    <SelectParameters>
                        <asp:ControlParameter ControlID="txtidop0" Name="idop" PropertyName="Text" Type="Int32" />
                        
                    </SelectParameters>
                </asp:SqlDataSource>
                
            </td>
            
        </tr>
       
       
       <tr>
        <td width="15%" class="auto-style3">
                كود/نوع الدفع</td>
            <td width="35%">
                                
                <asp:TextBox ID="txtkindpaynum" runat="server" Height="30px" Width="80px" 
                    CssClass="style4" ValidationGroup="btn11" ReadOnly="True"></asp:TextBox>
                
                              
                <asp:TextBox ID="txtkindpaystring" runat="server" Height="30px" Width="150px" 
                    CssClass="style4" ValidationGroup="btn11" ReadOnly="True"></asp:TextBox>
                
              
                &nbsp;</td>
            <td width="15%" class="auto-style3">رقم أمر الدفع/الشيك
                </td>
             <td width="35%">
                 <asp:TextBox ID="txtnumorder" runat="server" CssClass="style4" Height="30px" Width="240px" ReadOnly="True" ></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="auto-style3" width="25%">
                تاريخ التحويل/الإستحقاق</td>
            <td class="auto-style3">
                
                <asp:TextBox ID="txtdatconvrt" runat="server" Height="30px" Width="105px" 
                    CssClass="style4" ValidationGroup="btn11" ReadOnly="True"></asp:TextBox>
                
             
            </td>
            <td class="auto-style3" width="25%">
                اسم البنك </td>
               <td width="25%"  class="style4">
                   <asp:TextBox ID="txtbnk" runat="server" CssClass="style4" Height="30px" Width="240px" ReadOnly="True" ></asp:TextBox>
                   
                
               </td>
        </tr>
 <tr>
        <td width="15%">
                رصيد محجوز</td>
            <td width="35%">
                
               
                <asp:TextBox ID="txtblncrcvd" runat="server" CssClass="style4" Height="30px" Width="105px" ReadOnly="True"></asp:TextBox>
            </td>
            <td width="15%">
                الــقــيــمــة</td>
             <td width="35%">
                 <asp:TextBox ID="txtvlue" runat="server" CssClass="style4" Height="30px" ReadOnly="True" Width="105px"></asp:TextBox>
            </td>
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
                    Height="30px" OnClick="btnrcv_Click"  />
                 <asp:Button ID="Button9" runat="server" OnClick="Button9_Click" Text="Button" Visible="False" OnClientClick="target ='_blank';" />
            </td>
        </tr>
        
        <tr>
        <td width="15%">
                تاريخ</td>
            <td width="35%" align="right">
                
                <asp:TextBox ID="txtdatrep" runat="server" CssClass="style4" Height="30px" Width="105px" ValidationGroup="btn11"></asp:TextBox>
               
                <asp:Button ID="Button1" runat="server" Height="30px"  Text="عرض تقرير دفع نقدي" Width="120px" OnClick="Button1_Click" />
            </td>
            <td width="15%">
                &nbsp;</td>
             <td width="35%">
                 <asp:Button ID="Button2" runat="server" Height="30px"  Text="عرض تقرير غير نقدي" Width="120px" OnClick="Button2_Click"  /></td>
        </tr>
        
    </table>
    </asp:Panel>


                                              </td>
      </tr>
            <tr><td colspan="2" >
               <div id="dv4"  dir="rtl" style="width:800px; direction:rtl; height:272px; visibility:hidden; "> 
      
                  <table  id="tt1"  dir="rtl"    align="right" width="800" >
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
                <td style="text-align:center" >
                    ايصال سداد نقدية &nbsp;<asp:Label ID="lblkzyna22" runat="server" Text=""><%=lblkzyna2 %></asp:Label></td>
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
                    <asp:Label ID="lblkrshh" runat="server"><%=lblkrsh %></asp:Label>
                 </td>
                <td >
                    <asp:Label ID="lblgnhh" runat="server"><%=lblgnh %></asp:Label>
                 </td>
            </tr>
           
            <tr >
                <td >
                    وصل من السيد/<asp:Label ID="lblname22" runat="server" 
                        Text=""><%=lblname2 %></asp:Label>
                    
                </td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
            <tr >
                <td class="auto-style2" >
                    مبلغ و قدره/
                    <asp:Label ID="lblvlue2" runat="server"><%=lblvlue %></asp:Label>
                </td>
                <td class="auto-style2" >
                    </td>
                <td class="auto-style2" >
                    </td>
            </tr>
            <tr >
                <td class="auto-style2" >
                    قيمة/
                    <asp:Label ID="lbllod22" runat="server"><%=lbllod2 %></asp:Label>
&nbsp;طن مياه</td>
                <td class="auto-style2" >
                    </td>
                <td class="auto-style2" >
                    </td>
            </tr>
            <tr >
                <td  align="right">تحريرا في
                <asp:Label ID="lbldate22" runat="server"><%=lbldate2 %></asp:Label>
                
                </td>
                <td class="auto-style2" style="text-align: left">ختم الفرع
                      </td>
                <td style="text-align: left" colspan="2" class="auto-style2">
                    امين الخزنة </td>
            </tr>
           
            
            <tr >
                <td style="text-align:center" >
                    صورة للمواطن</td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
            <tr>
                <td colspan="3" style="text-align:center " >
                    -----------------------------------------------------------------------------------------------------------------------</td>
            </tr>
        </table>
        <table  id="tt2"  dir="rtl"    align="right" width="800" >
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
                <td style="text-align:center" >
                    ايصال سداد نقدية &nbsp;<asp:Label ID="Label9" runat="server" Text=""><%=lblkzyna2 %></asp:Label></td>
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
                    <asp:Label ID="Label14" runat="server"><%=lblkrsh %></asp:Label>
                 </td>
                <td >
                    <asp:Label ID="Label15" runat="server"><%=lblgnh %></asp:Label>
                 </td>
            </tr>
           
            <tr >
                <td >
                    وصل من السيد/<asp:Label ID="Label16" runat="server" 
                        Text=""><%=lblname2 %></asp:Label>
                    
                </td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
            <tr >
                <td class="auto-style2" >
                    مبلغ و قدره/
                    <asp:Label ID="Label17" runat="server"><%=lblvlue %></asp:Label>
                </td>
                <td class="auto-style2" >
                    </td>
                <td class="auto-style2" >
                    </td>
            </tr>
            <tr >
                <td class="auto-style2" >
                    قيمة/
                    <asp:Label ID="Label18" runat="server"><%=lbllod2 %></asp:Label>
&nbsp;طن مياه</td>
                <td class="auto-style2" >
                    </td>
                <td class="auto-style2" >
                    </td>
            </tr>
            <tr >
                <td class="auto-style2" style="text-align: left">ختم الفرع
                      </td>
                <td style="text-align: left" colspan="2" class="auto-style2">
                    امين الخزنة </td>
            </tr>
           
            <tr><td >تحريرا في
                <asp:Label ID="Label19" runat="server"><%=lbldate2 %></asp:Label>
                
                </td><td></td><td></td>
            </tr>
            <tr >
                <td style="text-align:center" >
                    صورة للخزينة</td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
            <tr>
                <td colspan="3" style="text-align:center " >
                    -----------------------------------------------------------------------------------------------------------------------</td>
            </tr>
        </table>
        <table  id="tt3"  dir="rtl"    align="right" width="800" >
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
                <td style="text-align:center" >
                    ايصال سداد نقدية &nbsp;<asp:Label ID="Label20" runat="server" Text=""><%=lblkzyna2 %></asp:Label></td>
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
                    <asp:Label ID="Label21" runat="server"><%=lblkrsh %></asp:Label>
                 </td>
                <td >
                    <asp:Label ID="Label22" runat="server"><%=lblgnh %></asp:Label>
                 </td>
            </tr>
           
            <tr >
                <td >
                    وصل من السيد/<asp:Label ID="Label23" runat="server" 
                        Text=""><%=lblname2 %></asp:Label>
                    
                </td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
            <tr >
                <td class="auto-style2" >
                    مبلغ و قدره/
                    <asp:Label ID="Label24" runat="server"><%=lblvlue %></asp:Label>
                </td>
                <td class="auto-style2" >
                    </td>
                <td class="auto-style2" >
                    </td>
            </tr>
            <tr >
                <td class="auto-style2" >
                    قيمة/
                    <asp:Label ID="Label25" runat="server"><%=lbllod2 %></asp:Label>
&nbsp;طن مياه</td>
                <td class="auto-style2" >
                    </td>
                <td class="auto-style2" >
                    </td>
            </tr>
            <tr >
                <td class="auto-style2" style="text-align: left">ختم الفرع
                      </td>
                <td style="text-align: left" colspan="2" class="auto-style2">
                    امين الخزنة </td>
            </tr>
            
            <tr><td >تحريرا في
                <asp:Label ID="Label26" runat="server"><%=lbldate2 %></asp:Label>
                
                </td><td></td><td></td>
            </tr>
            <tr >
                <td style="text-align:center" >
                    صورة للمراجعة</td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
            <tr>
                <td colspan="3" style="text-align:center " >
                    -----------------------------------------------------------------------------------------------------------------------</td>
            </tr>
        </table>
        <table  id="tt4"  dir="rtl"    align="right" width="800" >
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
                <td style="text-align:center" >
                    ايصال سداد نقدية &nbsp;<asp:Label ID="Label27" runat="server" Text=""><%=lblkzyna2 %></asp:Label></td>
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
                    <asp:Label ID="Label28" runat="server"><%=lblkrsh %></asp:Label>
                 </td>
                <td >
                    <asp:Label ID="Label29" runat="server"><%=lblgnh %></asp:Label>
                 </td>
            </tr>
           
            <tr >
                <td >
                    وصل من السيد/<asp:Label ID="Label30" runat="server" 
                        Text=""><%=lblname2 %></asp:Label>
                    
                </td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
            <tr >
                <td class="auto-style2" >
                    مبلغ و قدره/
                    <asp:Label ID="Label31" runat="server"><%=lblvlue %></asp:Label>
                </td>
                <td class="auto-style2" >
                    </td>
                <td class="auto-style2" >
                    </td>
            </tr>
            <tr >
                <td class="auto-style2" >
                    قيمة/
                    <asp:Label ID="Label32" runat="server"><%=lbllod2 %></asp:Label>
&nbsp;طن مياه</td>
                <td class="auto-style2" >
                    </td>
                <td class="auto-style2" >
                    </td>
            </tr>
            <tr >
                <td class="auto-style2" style="text-align: left">ختم الفرع
                      </td>
                <td style="text-align: left" colspan="2" class="auto-style2">
                    امين الخزنة </td>
            </tr>
           
            <tr><td >تحريرا في
                <asp:Label ID="Label33" runat="server"><%=lbldate2 %></asp:Label>
                
                </td><td></td><td></td>
            </tr>
            <tr >
                <td style="text-align:center" >
                    صورة للمنافذ</td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
           
        </table>
       

                  </div>

                <asp:Literal ID="Literal1" runat="server"></asp:Literal>
               <div id="dv3"   style="width:900px; direction:rtl; height:272px; visibility:hidden;">
            <asp:Repeater ID="Repeater1" runat="server"  >
                    <ItemTemplate >
                    <table  id="t1"  dir="rtl"     style="height:272px"  width="900">
                           <tr>
                               <td width="60%"   >
                               

            
                    الشركة القابضة لمياه الشرب و الصرف الصحي</td>
                <td   style="font-size: smaller" width="40%"  align="right">
                     الشركة القابضة لمياه الشرب و الصرف الصحي</td>
            </tr>
            <tr>
                <td  width="60%"  >
                    شركة مياه الشرب و الصرف الصحي بمطروح</td>
                 <td  style="font-size: smaller" width="40%"  align="right">
                    شركة مياه الشرب و الصرف الصحي بمطروح</td>
               
                  
            </tr>
            <tr >
                <td width="60%"    >
                    فرع مطروح</td>
                <td width="35%"  style="font-size: smaller" width="40%"  align="right">
                    فرع مطروح</td>
                
            </tr>
           
            
            <tr>
                <td width="60%"  >
                   &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;بون صرف مياه
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;تحريرا في /     <asp:Label ID="Label12" runat="server"><%#Eval("lbldat") %></asp:Label></td>
               
                 <td  width="40%" style="font-size: smaller"   align="right" >
                   &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;بون صرف مياه
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                تحريرا في /     <asp:Label ID="Label1" runat="server"><%#Eval("lbldat") %></asp:Label>
                </td>
            </tr>
       
            <tr ><td width="60%">
              <Table width="100%">
                  <tr>
                  <td width="70%" align="right">
                    
                اسم العميل/
                
                   
                        <asp:Label ID="Label10" runat="server"> <%#Eval("lblname") %></asp:Label>
                        </td>
                    <td width="30%" align="right">
                    رقم الايصال/
                 <asp:Label ID="Label2" runat="server"> <%#Eval("lblkzyna") %></asp:Label></td>
                  </tr>

              </Table></td><td>
              <Table style="font-size: smaller" width="100%">
                  <tr>
                  <td width="60%" align="right">
                    
                اسم العميل/
                
                   
                        <asp:Label ID="Label3" runat="server"> <%#Eval("lblname") %></asp:Label>
                        </td>
                    <td width="40%" align="right">
                    رقم الايصال/
                 <asp:Label ID="Label11" runat="server"> <%#Eval("lblkzyna") %></asp:Label></td>
                  </tr>

              </Table></td><td>
                     
                       </td></tr>
            <tr ><td width="60%">
              <Table width="100%">
                  <tr>
                  <td width="70%">
                    
                العنوان/
                
                  
                        <asp:Label ID="Label4" runat="server"> <%#Eval("lbladrs") %></asp:Label>
                        </td>
                    <td width="30%" align="right">
                    مسلسل البون/
                 <asp:Label ID="Label5" runat="server"> <%#Eval("lblnum") %></asp:Label></td>
                  </tr></Table></td><td>
              <Table style="font-size: smaller" width="100%">
                  <tr>
                  <td width="60%">
                    
                العنوان/
                
                  
                        <asp:Label ID="Label34" runat="server"> <%#Eval("lbladrs") %></asp:Label>
                        </td>
                    <td width="40%" align="right">
                    مسلسل البون/
                 <asp:Label ID="Label36" runat="server"> <%#Eval("lblnum") %></asp:Label></td>
                  </tr>
              </Table></td><td>
                     
                       </td></tr>
                           
                     
                      <tr ><td width="60%">
              <Table width="100%">
                  <tr>
                  <td width="70%" align="right">
                    
                الحمولة/
                
                   
                        <asp:Label ID="Label8" runat="server"> <%#Eval("lbllod") %></asp:Label></td>
                     <td width="30%" align="right"> 
                    رقم السيارة/
                 <asp:Label ID="Label35" runat="server"></asp:Label></td>
                  </tr>

              </Table></td><td>
              <Table style="font-size: smaller" width="100%">
              <tr>
                  <td width="60%" align="right">
                    
                الحمولة/
                
                   
                        <asp:Label ID="Label13" runat="server"> <%#Eval("lbllod") %></asp:Label></td>
                     <td width="40%" align="right"> 
                    رقم السيارة/
                 <asp:Label ID="Label37" runat="server"></asp:Label></td>
                  </tr>    
              </Table></td><td>
                     
                       </td></tr>
                  
                        <tr><td  width="60%" align="center">
     <svg id="barcode<%# Container.ItemIndex+1 %>"></svg>
      <script>  JsBarcode("#barcode<%# Container.ItemIndex+1 %>", <%#Eval("lblbarcode") %>,{
      width: 2,
      height: 60,
      displayValue: false});
    </script>
    </td><td >&nbsp;</td></tr>
                    
                           <tr><td colspan="2">----------------------------------------------------------------------------------------------------------------------------------

                               </td></tr>
                          </table>
                        
                            
                    </ItemTemplate>
                </asp:Repeater>
                     </div>
              <asp:Literal ID="lblprnt" runat="server"    ></asp:Literal>
              </td></tr>
      </table>
   
        

   
</asp:Content>
