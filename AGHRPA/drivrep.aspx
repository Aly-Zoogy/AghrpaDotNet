<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="drvlist_html.aspx.cs" Inherits="AGHRPA.drvlist_html" %>

<!DOCTYPE html>
<html dir="rtl" lang="ar">
<head runat="server">
    <meta charset="utf-8" />
    <title>خط سير السائق</title>

    <style>
        @page {
            size: A4 landscape;
            margin: 15mm;
        }

        body {
            font-family: "Arial", Tahoma;
            font-size: 12px;
            direction: rtl;
        }

        .header {
            width: 100%;
            margin-bottom: 15px;
        }

        .header-right {
            text-align: right;
            font-weight: bold;
            line-height: 1.8;
        }

        .header-center {
            text-align: center;
            margin-top: 10px;
            font-weight: bold;
        }

        table {
            width: 100%;
            border-collapse: collapse;
        }

        th, td {
            border: 1px solid #000;
            padding: 4px;
            text-align: center;
            vertical-align: middle;
        }

        th {
            background-color: #f2f2f2;
            font-weight: bold;
        }

        .notes {
            text-align: right;
        }

        @media print {
            button {
                display: none;
            }
        }
    </style>
</head>

<body>
<form runat="server">

    <!-- Header -->
    <div class="header">
        <div class="header-right">
            شركة مياه الشرب و الصرف الصحى بمطروح<br />
            غراب : <asp:Label ID="lblGharb" runat="server"></asp:Label>
        </div>

        <div class="header-center">
            اسم السائق :
            <asp:Label ID="lblDriver" runat="server"></asp:Label>
            &nbsp;&nbsp;&nbsp;&nbsp;
            تاريخ خط السير :
            <asp:Label ID="lblDate" runat="server"></asp:Label>
        </div>
    </div>

    <!-- Data Table -->
    <asp:Repeater ID="rptData" runat="server">
        <HeaderTemplate>
            <table>
                <thead>
                    <tr>
                        <th>رقم الإيصال</th>
                        <th>اسم العميل</th>
                        <th>المنطقة</th>
                        <th>العنوان</th>
                        <th>رقم المحمول</th>
                        <th>تليفون منزلي</th>
                        <th>ملاحظات</th>
                    </tr>
                </thead>
                <tbody>
        </HeaderTemplate>

        <ItemTemplate>
            <tr>
                <td><%# Eval("receipt_no") %></td>
                <td><%# Eval("customer_name") %></td>
                <td><%# Eval("area") %></td>
                <td><%# Eval("address") %></td>
                <td><%# Eval("mobile") %></td>
                <td><%# Eval("home_phone") %></td>
                <td class="notes"><%# Eval("notes") %></td>
            </tr>
        </ItemTemplate>

        <FooterTemplate>
                </tbody>
            </table>
        </FooterTemplate>
    </asp:Repeater>

</form>
</body>
</html>
