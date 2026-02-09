<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm2.aspx.cs" Inherits="AGHRPA.WebForm2" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
   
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
 
 
        <asp:Panel ID="Panel5" runat="server">
      <table  dir="rtl" width="260" style="font-size: small">
            <tr class="style6">
                <td class="style11">
                    الشركة القابضة لمياه الشرب و الصرف الصحي</td>
                <td colspan="2" rowspan="2" style="text-align: left" class="style7">
                    &nbsp;</td>
            </tr>
            <tr>
                <td class="style11">
                    شركة مياه الشرب و الصرف الصحي بمطروح</td>
            </tr>
            <tr class="style6">
                <td class="style11">
                    فرع مطروح</td>
                <td class="style7">
                    &nbsp;</td>
                <td class="style7">
                    &nbsp;</td>
            </tr>
           
            
            <tr class="style6">
                <td style="text-align: right" class="style12">
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; ايصال سداد نقدية&nbsp; </td>
                <td class="style7">
                    &nbsp;</td>
                <td class="style7">
                    &nbsp;</td>
            </tr>
              <tr class="style6">
                <td style="text-align: right" class="style12">
                  </td>
                <td class="style3">
                    قرش</td>
                <td class="style3">
                    جنيه</td>
            </tr>
             <tr class="style6">
                <td style="text-align: right" class="style12">
                  </td>
                <td class="style7">
                    00</td>
                <td class="style7">
                    12</td>
            </tr>
            <tr class="style3">
                <td style="text-align: center" class="style13">
                    رقم<asp:Label ID="lblnum" runat="server" Text="125"></asp:Label>
                    
                </td>
                <td class="style7">
                    &nbsp;</td>
                <td class="style7">
                    &nbsp;</td>
            </tr>
            <tr class="style3">
                <td class="style13">
                    وصل من السيد/<asp:Label ID="lblname" runat="server" 
                        Text="علي محمد علي محمد زوجي"></asp:Label>
                    
                </td>
                <td class="style7">
                    &nbsp;</td>
                <td class="style7">
                    &nbsp;</td>
            </tr>
            <tr class="style3">
                <td class="style15">
                    مبلغ و قدره/اثني عشر جنيها</td>
                <td class="style16">
                    </td>
                <td class="style16">
                    </td>
            </tr>
            <tr class="style3">
                <td class="style14">
                    قيمة/حمولة 10طن مياه</td>
                <td class="style7">
                    &nbsp;</td>
                <td class="style7">
                    &nbsp;</td>
            </tr>
            <tr class="style3">
                <td >
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; ختم الفرع<br /> </td>
                <td style="text-align: left" colspan="2">
                    امين الخزنة<br /> </td>
            </tr>
            <tr class="style3">
                <td class="style1">
                    <br /> </td>
                <td style="text-align: left" colspan="2" class="style1">
                    <br /> </td>
            </tr>
            <tr><td class="style13">تحريرا في
                <asp:Label ID="lbldate" runat="server" Text="8/10/2014"></asp:Label>
                
                </td><td></td><td></td>
            </tr>
            <tr class="style3">
                <td style="text-align: right" class="style12">
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; صورة للخزينة</td>
                <td class="style7">
                    &nbsp;</td>
                <td class="style7">
                    &nbsp;</td>
            </tr>
            <tr>
                <td style="text-align: left" class="style2">
                 <p></p>   </td>
                <td>
                    <b></b></td>
                <td>
                    <b></b></td>
            </tr>
        </table>
        <p>
    

        </asp:Panel>
        
         <asp:Button ID="Button2" runat="server" Text="Button2" onclick="Button2_Click" />
         <asp:Label ID="Label37" runat="server" Text="Label"   style="display:none" ></asp:Label>
  
    </form>
</body>
</html>
