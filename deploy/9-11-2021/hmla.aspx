<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="hmla.aspx.cs" Inherits="AGHRPA.hmla" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .style3
        {
            text-align: center;
            font-size: x-large;
        }
        .style4
        {
            width: 100%;
        }
        .style5
        {
            height: 32px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
   
    <table align="right" class="style4" dir="rtl"  bgcolor="#DFDFDF">
        <tr>
       
     
            <td colspan="2" width="95%">
             <p class="style3">
        إدارة الحملة</p>
                
                
               
        </td>
           <td width="5%">
 <asp:ImageButton ID="ImageButton1" runat="server"  PostBackUrl="~/morghorap.aspx" ImageUrl="~/img/2.jpg" Width="50" Height="50" />
        </td>
        </tr>
        
                
        <tr><td colspan="3">
     <asp:Panel ID="Panel1" runat="server" Direction="RightToLeft" GroupingText="إضافة سائق">
       <table>
       <tr>
       
            <td>
                رقم السيارة</td>
            <td>
                اسم السائق</td>
            <td>
                &nbsp;</td>
                </tr>
       
         </td>      
        </tr>
        
        <tr>
            <td class="style5" width="35%">
                <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
            </td>
            <td class="style5" width="35%">
                <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
            </td>
            <td class="style5">
                <asp:Button ID="Button1" runat="server" Text="إضافة" onclick="Button1_Click" />
            </td>
            </table>
        </asp:Panel>
        </tr>
        <tr>
            <td colspan="3">
             <asp:Panel ID="Panel2" runat="server" GroupingText="بيان بالسائقين">
               
                <asp:GridView ID="GridView1" runat="server" AllowSorting="True" 
                BorderColor="#999999" BorderStyle="None" BorderWidth="1px" CellPadding="3" 
                                                    GridLines="Vertical"
                    AutoGenerateColumns="False" DataKeyNames="id" 
                    DataSourceID="SqlDataSource1" Width="70%">
                    <AlternatingRowStyle BackColor="#DCDCDC" />
                    <Columns>
                        
                        <asp:BoundField DataField="car_num" HeaderText="رقم السيارة" 
                            SortExpression="car_num" />
                        <asp:BoundField DataField="nam" HeaderText="اسم السائق" SortExpression="nam" />
                        <asp:BoundField DataField="id" HeaderText="id" InsertVisible="False" 
                            ReadOnly="True" SortExpression="id" Visible="False" />
                            <asp:CommandField CancelText="الغاء" DeleteText="حذف" EditText="تعديل" 
                            ShowDeleteButton="True" ShowEditButton="True" UpdateText="تحديث" 
                            DeleteImageUrl="~/img/delete2.png" EditImageUrl="~/img/edit.png" />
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
                <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" 
                    DeleteCommand="DELETE FROM [drivr] WHERE [id] = @id" 
                    InsertCommand="INSERT INTO [drivr] ([nam], [car_num]) VALUES (@nam, @car_num)" 
                    SelectCommand="SELECT [id], [nam], [car_num] FROM [drivr] WHERE ([car_num] IS NOT NULL) ORDER BY [nam]" 
                    
                    UpdateCommand="UPDATE [drivr] SET [nam] = @nam, [car_num] = @car_num WHERE [id] = @id">
                    <DeleteParameters>
                        <asp:Parameter Name="id" Type="Int32" />
                    </DeleteParameters>
                    <InsertParameters>
                        <asp:Parameter Name="nam" Type="String" />
                        <asp:Parameter Name="car_num" Type="String" />
                    </InsertParameters>
                    <UpdateParameters>
                        <asp:Parameter Name="nam" Type="String" />
                        <asp:Parameter Name="car_num" Type="String" />
                        <asp:Parameter Name="id" Type="Int32" />
                    </UpdateParameters>
                </asp:SqlDataSource>
            </asp:Panel>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
    </table>
</asp:Content>
