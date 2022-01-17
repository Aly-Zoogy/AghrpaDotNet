<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="folow.aspx.cs" Inherits="AGHRPA.folow" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">

        .style8
        {
            height: 25px;
        }
        .style9
        {
            height: 48px;
        }
        
    .style6
    {
        text-align: right;
        }
        .style10
        {
            height: 48px;
        }
         .style11
        {
            width: 510px;
        }
        .style12
        {
            width: 136px;
        }
        .style13
        {
            height: 352px;
        }
        .style14
        {
            width: 789px;
            height: 25px;
        }
        .style15
        {
            width: 100%;
        }
        .style16
        {
            width: 245px;
        }
        .style17
        {
            width: 395px;
            text-align: right;
        }
        .style18
        {
            height: 48px;
            width: 395px;
        }
        .style19
        {
            height: 48px;
            width: 395px;
        }
        .style20
        {
        }
        .style21
        {
        }
        .style22
        {
        }
      .style23
      {
          width: 21px;
      }
      .style24
      {
          height: 352px;
          width: 21px;
      }
        .style25
        {
            height: 27px;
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
</script>
  
    <table align="center" class="style1">
      <tr>
            <td class="style8" align="center" colspan="3" bgcolor="#DFDFDF">
                
                <asp:Label ID="Label20" runat="server" Text="Label" Visible="False"></asp:Label>
                <asp:Label ID="Label21" runat="server" Text="Label" Visible="False"></asp:Label>
                
               <asp:DropDownList ID="DropDownList2" runat="server" AutoPostBack="True" 
                    DataSourceID="SqlDataSource4" DataTextField="korn" DataValueField="id" 
                    Height="30px" onselectedindexchanged="DropDownList2_SelectedIndexChanged" 
                    Width="150px" style="text-align: center" AppendDataBoundItems="True">
                </asp:DropDownList>
                <asp:SqlDataSource ID="SqlDataSource4" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" 
                    SelectCommand="SELECT [id],[korn] FROM [kor] ORDER BY [id]">
                </asp:SqlDataSource>
                
                <asp:Label ID="Label7" runat="server" 
                    style="text-align: center; font-size: x-large; font-weight: 700;" 
                    Text="متابعة غراب"></asp:Label>
                <br />
            </td>
      </tr>
        <tr>
            <td align="left">
                
                <asp:Panel ID="Panel3" runat="server" BackColor="#DFDFDF" Height="550px" 
                    style="margin-left: 0px; font-weight: 700;" Width="137px">
                    <table align="center" class="style12">
                        <tr>
                            <td align="center">
                                <asp:Label ID="Label13" runat="server" Text="جاري التوصيل"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="style13" valign="top">
                                <asp:ListBox ID="ListBox2" runat="server" DataSourceID="SqlDataSource2" 
                                    DataTextField="id" DataValueField="id" Height="468px" Width="130px" 
                                    AutoPostBack="True" onselectedindexchanged="ListBox2_SelectedIndexChanged">
                                </asp:ListBox>
                                <asp:SqlDataSource ID="SqlDataSource2" runat="server" 
                                    ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" 
                                    
                                    SelectCommand="SELECT [id] FROM [koraptmp] WHERE (isnull(DATEDIFF(DAY, dat_hgz, GETDATE()),0)<(select num from show_gt where id=1)) AND (([flg] = @flg) AND ([ghrp] = @ghrp)) ORDER BY [id]">
                                    <SelectParameters>
                                        <asp:Parameter DefaultValue="1" Name="flg" Type="Int32" />
                                        <asp:ControlParameter ControlID="DropDownList2" Name="ghrp" 
                                            PropertyName="SelectedValue" Type="String" />
                                    </SelectParameters>
                                </asp:SqlDataSource>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                <asp:Label ID="Label14" runat="server" Text="Label"></asp:Label>
                                &nbsp;&nbsp;
                                <asp:Label ID="Label15" runat="server" Text="عدد الإيصالات"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </td>
            <td align="center">
    <asp:Panel ID="Panel2" runat="server" BackColor="#DFDFDF" Width="510px" Height="550px">
     <table align="center" class="style11">
       <tr>
       <td>&nbsp;</td>
       <td align="right" class="style17">
           <asp:TextBox ID="TextBox5" runat="server" Height="30px" Width="150px" 
               CssClass="style6"></asp:TextBox>
           </td>
       <td align="right">
           <asp:Label ID="Label16" runat="server" Text="رقـم الإيصال" CssClass="style20"></asp:Label>
           </td>
       </tr>
        <tr>
            <td class="style9">
            </td>
            <td align="right" class="style18">
            <asp:TextBox ID="TextBox1" runat="server" style="margin-left: 0px; text-align: right;" 
                Width="260px" CssClass="style6" Height="30px"></asp:TextBox>
            </td>
            <td align="right" class="style9">
                <asp:Label ID="Label1" runat="server" Text="اسم المواطن" CssClass="style6"></asp:Label>
            </td>
        </tr>
        <tr>
            <td class="style10">
            </td>
            <td align="right" class="style18">
                <asp:TextBox ID="TextBox7" runat="server" Height="30px" Width="260px" 
                    CssClass="style6"></asp:TextBox>
            </td>
            <td align="right" class="style10">
                <asp:Label ID="Label2" runat="server" Text="الـمـنـطـقـة" CssClass="style6"></asp:Label>
            </td>
        </tr>
        <tr>
            <td class="style10">
            </td>
            <td align="right" class="style18">
            <asp:TextBox ID="TextBox2" runat="server" Width="392px" CssClass="style6" 
                Height="30px"></asp:TextBox>
            </td>
            <td align="right" class="style10">
                <asp:Label ID="Label3" runat="server" Text="الــعــنــوان" CssClass="style6"></asp:Label>
            </td>
        </tr>
        <tr>
            <td class="style10">
            </td>
            <td align="right" class="style19">

                <table align="center" class="style15">
                    <tr>
                        <td align="left">
                            <table align="right" class="style15">
                                <tr>
                                    <td>
                                        <asp:TextBox ID="TextBox11" runat="server" Height="30px" Width="150px" 
                                            CssClass="style6"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label18" runat="server" CssClass="style22" Text="مـنـزل"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td align="right">
                            <asp:TextBox ID="TextBox3" runat="server" CssClass="style6" Height="30px" 
                                style="margin-left: 0px" Width="150px"></asp:TextBox>
                        </td>
                    </tr>
                </table>
            </td>
            <td align="right" class="style10">
                <asp:Label ID="Label4" runat="server" Text="محمول" CssClass="style6"></asp:Label>
            </td>
        </tr>
        <tr>
            <td class="style10">
            </td>
            <td align="right" class="style18">
                <asp:TextBox ID="TextBox8" runat="server" Height="30px" Width="150px" 
                    CssClass="style6"></asp:TextBox>
            </td>
            <td align="right" class="style10">
                <asp:Label ID="Label5" runat="server" Text="حـــمــــولــة" CssClass="style6"></asp:Label>
            </td>
        </tr>
        <tr>
            <td class="style10">
            </td>
            <td align="right" class="style19">
                <table align="center" class="style15">
                    <tr>
                        <td>
                            <table align="center" class="style15">
                                <tr>
                                    <td align="left">
                                        <asp:TextBox ID="TextBox6" runat="server" Height="30px" Width="150px" 
                                            CssClass="style6"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label6" runat="server" CssClass="style21" Text="التوقيت"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td align="right">
                            <asp:TextBox ID="TextBox9" runat="server" CssClass="style6" Height="30px" 
                                style="margin-left: 0px" Width="150px"></asp:TextBox>
                        </td>
                    </tr>
                </table>
            </td>
            <td align="right" class="style10">
                <asp:Label ID="Label22" runat="server" Text="تاريخ الحجز" CssClass="style6"></asp:Label>
            </td>
        </tr>
        
        
                
        <tr>
            <td class="style10">
            </td>
            <td align="right" class="style19">
                <table align="center" class="style15">
                    <tr>
                        <td>
                            <table align="center" class="style15">
                                <tr>
                                    <td align="left">
                                        <asp:TextBox ID="TextBox10" runat="server" Height="30px" Width="150px" 
                                            CssClass="style6"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label17" runat="server" CssClass="style21" Text="التوقيت"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td align="right">
                            <asp:TextBox ID="TextBox4" runat="server" CssClass="style6" Height="30px" 
                                style="margin-left: 0px" Width="150px"></asp:TextBox>
                        </td>
                    </tr>
                </table>
            </td>
            <td align="right" class="style10">
                <asp:Label ID="Label11" runat="server" Text="تاريخ التوصيل" CssClass="style6"></asp:Label>
            </td>
        </tr>
        <tr>
            <td class="style10">
            </td>
            <td align="right" class="style18">
                <asp:CompareValidator ID="CompareValidator1" runat="server" 
                    ControlToValidate="DropDownList1" ErrorMessage="يجب ادخال اسم السائق" 
                    ForeColor="#CC3300" Operator="NotEqual" ValueToCompare="اختر سائق" 
                    ValidationGroup="gr1"></asp:CompareValidator>
                <asp:DropDownList ID="DropDownList1" runat="server" 
                    DataSourceID="SqlDataSource3" DataTextField="nam" DataValueField="nam" 
                    Height="30px" Width="260px" CssClass="style6">
                </asp:DropDownList>
                <asp:SqlDataSource ID="SqlDataSource3" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" 
                    SelectCommand="SELECT [nam] FROM [drivr] ORDER BY [nam]">
                </asp:SqlDataSource>
            </td>
            <td align="right" class="style10">
                <asp:Label ID="Label12" runat="server" Text="اسم السائق" CssClass="style6"></asp:Label>
            </td>
        </tr>
        <tr>
            <td class="style10">
            </td>
            <td align="right" class="style18">
            <asp:TextBox ID="TextBox13" runat="server" Width="392px" CssClass="style6" 
                Height="30px"></asp:TextBox>
            </td>
            <td align="right" class="style10">
                <asp:Label ID="Label25" runat="server" Text="ملاحظات" CssClass="style6"></asp:Label>
            </td>
        </tr>
        <tr>
            <td class="style10" colspan="3" align="center">
                <table  class="style15">
                    <tr>
                        <td  >
                            <asp:Button ID="Button2" runat="server" CssClass="style6" Height="33px" 
                                style="font-size: large" Text="تم التوصيل" Width="133px" 
                                onclick="Button2_Click" />
                        </td>
                        <td >
                            <asp:Button ID="Button1" runat="server" CssClass="style6" Height="33px" 
                                style="font-size: large" Text="جاري التوصيل" Width="133px" 
                                onclick="Button1_Click" ValidationGroup="gr1" />
                        </td>
                        <td >
                            <asp:Button ID="Button3" runat="server" CssClass="style6" Height="33px" 
                                style="font-size: large" Text="تسجيل ملاحظة" Width="133px" 
                                onclick="Button3_Click"/>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    </asp:Panel>
   
            </td>
            <td align="right">
               
                  <asp:Panel ID="Panel1" runat="server" BackColor="#DFDFDF" Height="550px" 
                    style="margin-left: 0px; font-weight: 700;" Width="137px">
                    <asp:ScriptManager ID="ScriptManager1" runat="server">
                                </asp:ScriptManager>
                     
                    
                   
                      
                              <table align="center" class="style12">
                                  <tr>
                                      <td align="center" class="style23">
                                          <asp:Timer ID="Timer1" runat="server" ontick="Timer1_Tick">
                                          </asp:Timer>
                                          <asp:Label ID="Label8" runat="server" Text="إيـصـالات جـديـدة"></asp:Label>
                                      </td>
                                  </tr>
                                  <tr>
                                      <td class="style24" valign="top">
                                          <asp:ListBox ID="ListBox1" runat="server" DataSourceID="SqlDataSource1" 
                                              DataTextField="id" DataValueField="id" EnableViewState="False" Height="468px" 
                                              onselectedindexchanged="ListBox1_SelectedIndexChanged" style="margin-top: 0px" 
                                              Width="130px" AutoPostBack="True"></asp:ListBox>
                                          <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
                                              ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" 
                                              
                                              SelectCommand="SELECT [id] FROM [koraptmp] WHERE (isnull(DATEDIFF(DAY, dat_hgz, GETDATE()),0)<(select num from show_gt where id=1)) AND (([flg] = @flg) AND ([ghrp] = @ghrp)) ORDER BY [id]">
                                              <SelectParameters>
                                                  <asp:Parameter DefaultValue="0" Name="flg" Type="Int32" />
                                                  <asp:ControlParameter ControlID="DropDownList2" Name="ghrp" 
                                                      PropertyName="SelectedValue" Type="String" />
                                              </SelectParameters>
                                          </asp:SqlDataSource>
                                      </td>
                                  </tr>
                                  <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                          <ContentTemplate>   
                                  <tr>
                                      <td align="right">
                                    
                                          <asp:Label ID="Label10" runat="server" Text="Label"></asp:Label>
                    
                                          &nbsp;&nbsp;
                                          <asp:Label ID="Label9" runat="server" Text="عدد الإيصالات"></asp:Label>
                                      </td>
                                  </tr>
                                       </ContentTemplate>
                      </asp:UpdatePanel>
                              </table>
                        
                   
                </asp:Panel>
                
            </td>
        </tr>
        <tr>
            <td class="style8" align="center" colspan="3" bgcolor="#DFDFDF" height="25">
                <asp:LinkButton ID="LinkButton1" runat="server" onclick="LinkButton1_Click">خطوط سير السائقين</asp:LinkButton>
                <br />
                <asp:Panel ID="Panel4" runat="server" Direction="RightToLeft" Visible="False" 
                    Width="100%">
                    <table align="right" class="style15" dir="rtl">
                        <tr>
                            <td>
                                <asp:Label ID="Label23" runat="server" CssClass="style6" Text="اسم السائق"></asp:Label>
                            </td>
                            <td>
                                <asp:DropDownList ID="DropDownList3" runat="server" CssClass="style6" 
                                    DataSourceID="SqlDataSource3" DataTextField="nam" DataValueField="nam" 
                                    Height="30px" Width="260px">
                                </asp:DropDownList>
                            </td>
                            <td>
                                <asp:Label ID="Label24" runat="server" CssClass="style6" Text="الـتـاريـخ"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="TextBox12" runat="server" CssClass="style6" Height="30px" 
                                    Width="150px"></asp:TextBox>
                            </td>
                            <td>
                                <asp:Button ID="btndriv" runat="server" Text="طباعة" onclick="btndriv_Click" /></td>
                        </tr>
                    </table>
                </asp:Panel>
                </td>
        </tr>
        <tr>
            <td class="style8" align="center" colspan="3" bgcolor="#DFDFDF" height="25">
                <img class="style14" src="img/down%20agreba.jpg" /></td>
        </tr>
    </table>
    
        <div id="dv3" style="display:none">
        <table  id="t1"  dir="rtl" width="260" style="font-size: small">
            <tr >
                <td >
                    
                    الشركة القابضة لمياه الشرب و الصرف الصحي
                </td>
                <td colspan="2" rowspan="2" style="text-align: left" >
                    &nbsp;</td>
            </tr>
            <tr>
                <td class="style25" >
                   
                    شركة مياه الشرب و الصرف الصحي بمطروح
                </td>
            </tr>
            <tr >
                <td >
                    
                    فرع مطروح
                </td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
           
            
            <tr >
                <td style="text-align: right" >
                    
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;خط سير سائق</h5>
                </td>
                <td >
                    &nbsp;</td>
                <td >
                    &nbsp;</td>
            </tr>
          </table>  
          <table dir="rtl" width="260" style="font-size: small">
              <tr >
                <td style="text-align: right"  >
                   
                        
                           
                               
                                اسـم الســائق
                            </td>
                            <td>
                                <asp:Label ID="lbldrv" runat="server" Text="Label"></asp:Label>
                            </td>
                       
                        <tr>
                            <td>
                               
                                رقم االإيصال
                            </td>
                            <td>
                                <asp:Label ID="lblnum" runat="server" Text="Label"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                
                                اسم المواطن
                            </td>
                            <td>
                                <asp:Label ID="lblname" runat="server" Text="Label"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                
                                المنطقة
                            </td>
                            <td>
                                <asp:Label ID="lblplac" runat="server" Text="Label"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                
                                العـنـوان
                            </td>
                            <td>
                                <asp:Label ID="lbladrs" runat="server" Text="Label"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                
                                    محمول
                            </td>
                            <td>
                               
                                <asp:Label ID="lblphon1" runat="server" Text="Label"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                
                                تليفون
                            </td>
                            <td>
                                <asp:Label ID="lblphon2" runat="server" Text="Label"></asp:Label>
                               
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                
                               
                                <table class="style15" dir="rtl" style="font-size: small">
                                    <tr>
                                        <td>
                                            تحريرا في</td>
                                        <td>
                                            <asp:Label ID="lbldate" runat="server" Text="Label"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="lbltime" runat="server" Text="Label"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                                
                               
                            </td>
                        </tr>

                    </table>
                 
        </div>
         <asp:Label ID="lblprnt" runat="server" Text="print"   style="display:none"></asp:Label>
</asp:Content>