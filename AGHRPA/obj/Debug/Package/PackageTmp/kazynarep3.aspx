<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="kazynarep3.aspx.cs" Inherits="AGHRPA.kazynarep3" %>

<%@ Register assembly="DevExpress.Web.v19.1, Version=19.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web" tagprefix="dx" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
  
    
    </style>
</head>
<body>
    <form id="form1" runat="server">
    
        <div style="width:1200px">

            <center>
            <table >
                <tr style="text-align:right;font-size:17px;">
                    <td  >شركة مياه الشرب و الصرف الصحي بمطروح<br />
 القطاع التجاري<br />
                        الادارة العامة للإيرادات و التحصيل 
                        <br />
                        <br />
                    </td>
                </tr>
          
                <tr style="align-content:center">
                
                    <td style="text-align:center;font-size:20px;">
                        
                        كشف بيانات متحصلات عن يوم<br /><br /><br /></td>
                    
                </tr>   

                <tr>
                    <td>
                        <dx:ASPxGridView ID="ASPxGridView1" runat="server" AutoGenerateColumns="False" DataSourceID="SqlDataSource1" Theme="Aqua">
                            <SettingsPager Visible="False">
                            </SettingsPager>
                            <Columns>
                                <dx:GridViewDataTextColumn FieldName="id" VisibleIndex="0">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn FieldName="nam" VisibleIndex="1">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn FieldName="num_tw" VisibleIndex="2">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn FieldName="knd_tw" VisibleIndex="3">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn FieldName="wat" VisibleIndex="4" ReadOnly="True">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn FieldName="shp" VisibleIndex="5" ReadOnly="True">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn FieldName="drypa" VisibleIndex="6" ReadOnly="True">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn FieldName="nakl" VisibleIndex="7" ReadOnly="True">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn FieldName="frok" VisibleIndex="8" ReadOnly="True">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn FieldName="other" VisibleIndex="9" ReadOnly="True">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn FieldName="sm" VisibleIndex="10">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn FieldName="dat" VisibleIndex="11" ReadOnly="True">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn FieldName="prv" VisibleIndex="12">
                                </dx:GridViewDataTextColumn>
                            </Columns>
                          
                        </dx:ASPxGridView>
                    </td>
                </tr>
                <tr>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td>
                        <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:aghrpaConnectionString %>" SelectCommand="set language british SELECT        id, nam, num_tw, knd_tw, watrk + watrg AS wat, shpk + shpg AS shp, drypak + drypag AS drypa, nklk + nklg AS nakl, frokk + frokg AS frok, othrk + othrg AS other, sm, FORMAT(dat, 'yyyy/MM/dd') AS dat, prv
FROM            dbo.kzy
 where dat=@d and prv=@k order by id">
                            <SelectParameters>
                                <asp:QueryStringParameter Name="d" QueryStringField="dat" />
                                <asp:QueryStringParameter Name="k" QueryStringField="prv" />
                            </SelectParameters>
                        </asp:SqlDataSource>
                    </td>
                </tr>
            </table>

            </center>


        </div>
         
    </form>
</body>
</html>
