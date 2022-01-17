<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="mainprint.aspx.cs" Inherits="safe.mainprint" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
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
            width: 369px;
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
        .style10
        {
            width: 350px;
        }
        .style13
        {
            width: 370px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        <table align="center" class="style1">
            <tr>
                <td align="right">
                    <asp:Panel ID="Panel1" runat="server" Direction="RightToLeft" 
                        GroupingText="صورة للخزينة" style="font-size: large">
                        <table class="style2">
                            <tr>
                                <td>
                                    <table class="style2">
                                        <tr>
                                            <td class="style13">
                                                الشركة القابضة لمياه الشرب و الصرف الصحي</td>
                                            <td class="style8">
                                                &nbsp;</td>
                                            <td>
                                                قرش</td>
                                            <td class="style4">
                                                جنية</td>
                                            <td rowspan="3" width="150">
                                                <asp:ImageButton ID="ImageButton1" runat="server" Height="100px" 
                                                    ImageUrl="~/images/100x100.jpg" Width="100px" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="style13">
                                                &nbsp;شركة مياه الشرب و الصرف الصحي بمطروح&nbsp;</td>
                                            <td class="style3">
                                                <strong style="text-align: left">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; إيصال إستلام نقدية</strong></td>
                                            <td>
                                                <asp:Label ID="Label8" runat="server" Text="Label"></asp:Label>
                                            </td>
                                            <td class="style4">
                                                <asp:Label ID="Label7" runat="server" Text="Label"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="style13">
                                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; الفرع&nbsp;
                                                <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
                                            </td>
                                            <td class="style3">
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                            <td class="style4">
                                                &nbsp;</td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <table class="style2">
                                        <tr>
                                            <td class="style5">
                                                &nbsp;</td>
                                            <td class="style7">
                                                &nbsp;</td>
                                            <td class="style6">
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td class="style5">
                                                &nbsp;</td>
                                            <td class="style7">
                                                &nbsp;</td>
                                            <td class="style6">
                                                رقم&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                <asp:Label ID="Label2" runat="server" Text="Label"></asp:Label>
                                            </td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td class="style5">
                                                وصل من السيد</td>
                                            <td class="style7">
                                                <asp:Label ID="Label3" runat="server" Text="Label"></asp:Label>
                                            </td>
                                            <td class="style6">
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td class="style5">
                                                مبلغ و قدرة</td>
                                            <td class="style7">
                                                <asp:Label ID="Label4" runat="server" Text="Label"></asp:Label>
                                            </td>
                                            <td class="style9">
                                                ختم الفرع</td>
                                            <td>
                                                <b>أمين الخزينة</b></td>
                                        </tr>
                                        <tr>
                                            <td class="style5">
                                                قيمة</td>
                                            <td class="style7">
                                                <asp:Label ID="Label5" runat="server" Text="Label"></asp:Label>
                                            </td>
                                            <td class="style6">
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td class="style5">
                                                تحرير في
                                            </td>
                                            <td class="style7">
                                                <asp:Label ID="Label6" runat="server" Text="Label"></asp:Label>
                                            </td>
                                            <td class="style6">
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td class="style5">
                                                &nbsp;</td>
                                            <td class="style7">
                                                &nbsp;</td>
                                            <td class="style6">
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </td>
            </tr>
            <tr>
                <td align="right">
                    <asp:Panel ID="Panel2" runat="server" Direction="RightToLeft" 
                        GroupingText="صورة لأمين المخزن" style="font-size: large">
                        <table class="style2">
                            <tr>
                                <td>
                                    <table class="style2">
                                        <tr>
                                            <td class="style13">
                                                الشركة القابضة لمياه الشرب و الصرف الصحي</td>
                                            <td class="style8">
                                                &nbsp;</td>
                                            <td>
                                                قرش</td>
                                            <td class="style4">
                                                جنية</td>
                                            <td rowspan="3" width="150">
                                                <asp:ImageButton ID="ImageButton2" runat="server" Height="100px" 
                                                    ImageUrl="~/images/100x100.jpg" Width="100px" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="style13">
                                                &nbsp;شركة مياه الشرب و الصرف الصحي بمطروح&nbsp;</td>
                                            <td class="style3">
                                                <strong>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; إيصال إستلام نقدية</strong></td>
                                            <td>
                                                <asp:Label ID="Label10" runat="server" Text="Label"></asp:Label>
                                            </td>
                                            <td class="style4">
                                                <asp:Label ID="Label9" runat="server" Text="Label"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="style13">
                                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; الفرع&nbsp;
                                                <asp:Label ID="Label11" runat="server" Text="Label"></asp:Label>
                                            </td>
                                            <td class="style3">
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                            <td class="style4">
                                                &nbsp;</td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <table class="style2">
                                        <tr>
                                            <td class="style5">
                                                &nbsp;</td>
                                            <td class="style7">
                                                &nbsp;</td>
                                            <td class="style6">
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td class="style5">
                                                &nbsp;</td>
                                            <td class="style7">
                                                &nbsp;</td>
                                            <td class="style6">
                                                رقم&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                <asp:Label ID="Label12" runat="server" Text="Label"></asp:Label>
                                            </td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td class="style5">
                                                وصل من السيد</td>
                                            <td class="style7">
                                                <asp:Label ID="Label13" runat="server" Text="Label"></asp:Label>
                                            </td>
                                            <td class="style6">
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td class="style5">
                                                مبلغ و قدرة</td>
                                            <td class="style7">
                                                <asp:Label ID="Label14" runat="server" Text="Label"></asp:Label>
                                            </td>
                                            <td class="style9">
                                                ختم الفرع</td>
                                            <td>
                                                <b>أمين الخزينة</b></td>
                                        </tr>
                                        <tr>
                                            <td class="style5">
                                                قيمة</td>
                                            <td class="style7">
                                                <asp:Label ID="Label15" runat="server" Text="Label"></asp:Label>
                                            </td>
                                            <td class="style6">
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td class="style5">
                                                تحرير في
                                            </td>
                                            <td class="style7">
                                                <asp:Label ID="Label16" runat="server" Text="Label"></asp:Label>
                                            </td>
                                            <td class="style6">
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td class="style5">
                                                &nbsp;</td>
                                            <td class="style7">
                                                &nbsp;</td>
                                            <td class="style6">
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </td>
            </tr>
            <tr>
                <td align="right">
                    <asp:Panel ID="Panel3" runat="server" Direction="RightToLeft" 
                        GroupingText="صورة بالملف" style="font-size: large">
                        <table class="style2">
                            <tr>
                                <td>
                                    <table class="style2">
                                        <tr>
                                            <td class="style13">
                                                الشركة القابضة لمياه الشرب و الصرف الصحي</td>
                                            <td class="style8">
                                                &nbsp;</td>
                                            <td>
                                                قرش</td>
                                            <td class="style4">
                                                جنية</td>
                                            <td rowspan="3" width="150">
                                                <asp:ImageButton ID="ImageButton3" runat="server" Height="100px" 
                                                    ImageUrl="~/images/100x100.jpg" Width="100px" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="style13">
                                                &nbsp;شركة مياه الشرب و الصرف الصحي بمطروح&nbsp;</td>
                                            <td class="style3">
                                                <strong>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; إيصال إستلام نقدية</strong></td>
                                            <td>
                                                <asp:Label ID="Label18" runat="server" Text="Label"></asp:Label>
                                            </td>
                                            <td class="style4">
                                                <asp:Label ID="Label17" runat="server" Text="Label"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="style13">
                                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; الفرع&nbsp;&nbsp;
                                                <asp:Label ID="Label19" runat="server" Text="Label"></asp:Label>
                                            </td>
                                            <td class="style3">
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                            <td class="style4">
                                                &nbsp;</td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <table class="style2">
                                        <tr>
                                            <td class="style5">
                                                &nbsp;</td>
                                            <td class="style7">
                                                &nbsp;</td>
                                            <td class="style6">
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td class="style5">
                                                &nbsp;</td>
                                            <td class="style7">
                                                &nbsp;</td>
                                            <td class="style6">
                                                رقم&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                <asp:Label ID="Label20" runat="server" Text="Label"></asp:Label>
                                            </td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td class="style5">
                                                وصل من السيد</td>
                                            <td class="style7">
                                                <asp:Label ID="Label21" runat="server" Text="Label"></asp:Label>
                                            </td>
                                            <td class="style6">
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td class="style5">
                                                مبلغ و قدرة</td>
                                            <td class="style7">
                                                <asp:Label ID="Label22" runat="server" Text="Label"></asp:Label>
                                            </td>
                                            <td class="style9">
                                                ختم الفرع</td>
                                            <td>
                                                <b>أمين الخزينة</b></td>
                                        </tr>
                                        <tr>
                                            <td class="style5">
                                                قيمة</td>
                                            <td class="style7">
                                                <asp:Label ID="Label23" runat="server" Text="Label"></asp:Label>
                                            </td>
                                            <td class="style6">
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td class="style5">
                                                تحرير في
                                            </td>
                                            <td class="style7">
                                                <asp:Label ID="Label24" runat="server" Text="Label"></asp:Label>
                                            </td>
                                            <td class="style6">
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td class="style5">
                                                &nbsp;</td>
                                            <td class="style7">
                                                &nbsp;</td>
                                            <td class="style6">
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </td>
            </tr>
            <tr>
                <td align="right">
                    <asp:Panel ID="Panel4" runat="server" Direction="RightToLeft" 
                        GroupingText="أصل للدافع" style="font-size: large">
                        <table class="style2">
                            <tr>
                                <td>
                                    <table class="style2">
                                        <tr>
                                            <td class="style13">
                                                الشركة القابضة لمياه الشرب و الصرف الصحي</td>
                                            <td class="style8">
                                                &nbsp;</td>
                                            <td>
                                                قرش</td>
                                            <td class="style4">
                                                جنية</td>
                                            <td rowspan="3" width="150">
                                                <asp:ImageButton ID="ImageButton4" runat="server" Height="100px" 
                                                    ImageUrl="~/images/100x100.jpg" Width="100px" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="style13">
                                                &nbsp;شركة مياه الشرب و الصرف الصحي بمطروح&nbsp;</td>
                                            <td class="style3">
                                                <strong>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; إيصال إستلام نقدية</strong></td>
                                            <td>
                                                <asp:Label ID="Label26" runat="server" Text="Label"></asp:Label>
                                            </td>
                                            <td class="style4">
                                                <asp:Label ID="Label25" runat="server" Text="Label"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="style13">
                                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; الفرع&nbsp;&nbsp;&nbsp;
                                                <asp:Label ID="Label27" runat="server" Text="Label"></asp:Label>
                                            </td>
                                            <td class="style3">
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                            <td class="style4">
                                                &nbsp;</td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <table class="style2">
                                        <tr>
                                            <td class="style5">
                                                &nbsp;</td>
                                            <td class="style7">
                                                &nbsp;</td>
                                            <td class="style6">
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td class="style5">
                                                &nbsp;</td>
                                            <td class="style7">
                                                &nbsp;</td>
                                            <td class="style6">
                                                رقم&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                <asp:Label ID="Label28" runat="server" Text="Label"></asp:Label>
                                            </td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td class="style5">
                                                وصل من السيد</td>
                                            <td class="style7">
                                                <asp:Label ID="Label29" runat="server" Text="Label"></asp:Label>
                                            </td>
                                            <td class="style6">
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td class="style5">
                                                مبلغ و قدرة</td>
                                            <td class="style7">
                                                <asp:Label ID="Label30" runat="server" Text="Label"></asp:Label>
                                            </td>
                                            <td class="style6">
                                                ختم الفرع</td>
                                            <td>
                                                أمين الخزينة</td>
                                        </tr>
                                        <tr>
                                            <td class="style5">
                                                قيمة</td>
                                            <td class="style7">
                                                <asp:Label ID="Label31" runat="server" Text="Label"></asp:Label>
                                            </td>
                                            <td class="style6">
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td class="style5">
                                                تحرير في
                                            </td>
                                            <td class="style7">
                                                <asp:Label ID="Label32" runat="server" Text="Label"></asp:Label>
                                            </td>
                                            <td class="style6">
                                                &nbsp;</td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <asp:Button ID="Button1" runat="server" Height="37px" onclick="Button1_Click" 
                        style="font-weight: 700; font-size: x-large" Text="طباعه" Width="153px" />
                </td>
            </tr>
        </table>
    
    </div>
    </form>
</body>
</html>
