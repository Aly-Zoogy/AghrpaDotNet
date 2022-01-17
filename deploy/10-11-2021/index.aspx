<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="index.aspx.cs" Inherits="AGHRPA.index" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

<title>it</title>
<meta http-equiv="Content-Type" content="text/html; charset=utf-8">
<!-- ImageReady Styles (grab.psd) -->
<style type="text/css">
<!--

#Table_01 {
	position:absolute;
	left:250px;
	top:150px;
	width:798px;
	height:400px;
}

#grab-01 {
	position:absolute;
	left:0px;
	top:0px;
	width:798px;
	height:191px;
}

#grab-02 {
	position:absolute;
	left:0px;
	top:191px;
	width:193px;
	height:209px;
}

#grab-03 {
	position:absolute;
	left:193px;
	top:191px;
	width:198px;
	height:119px;
	background-image: url(images/grab_03.jpg);
}

#grab-04 {
	position:absolute;
	left:391px;
	top:191px;
	width:407px;
	height:209px;
}

#grab-05 {
	position:absolute;
	left:193px;
	top:310px;
	width:198px;
	height:90px;
	background-image: url(images/grab_05.png);
}
.oo {	background-image: url(images/aaa_03.png);
}
#aaa-03 {	position:absolute;
	left:193px;
	top:191px;
	width:198px;
	height:125px;
}

    .style1
    {
        text-align: center;
    }

-->
</style>
<!-- End ImageReady Styles -->
</head>
<body style=" margin-top: 0px; margin-bottom: 0px; margin-left: 0px; margin-right: 0px;" bgcolor="#c2c2c2">
    <form id="form1" runat="server">
<!-- ImageReady Slices (grab.psd) -->
<div id="Table_01">
	<div id="grab-01">
		<img src="images/grab_01.png" width="798" height="191" alt="">
	</div>
  <div id="grab-02">
		<img src="images/grab_02.png" width="193" height="209" alt="">
	</div>
  <div id="grab-03">
    <label>Username&nbsp;
      <br />
&nbsp;<asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
&nbsp;<br>
Password<br>
  &nbsp;<asp:TextBox ID="TextBox1" runat="server" TextMode="Password"></asp:TextBox>
  </label>
  </div>
  <div id="grab-04">
	  <img src="images/grab_04.png" width="407" height="209" alt="">
  </div>
	<div id="grab-05">
	    <asp:Button ID="Button1" runat="server" Text="Login" onclick="Button1_Click" />
&nbsp;</div>
</div>
<!-- End ImageReady Slices -->
   <center> 
       <asp:Label ID="Label5" runat="server" Text="Label" Visible="False"></asp:Label>
       <asp:Label ID="Label2" runat="server" Text="Label" Visible="False"></asp:Label>
       <asp:Label ID="Label3" runat="server" Text="Label" Visible="False"></asp:Label>
       <asp:Label ID="Label4" runat="server" Text="Label" Visible="False"></asp:Label>
       <asp:Label ID="Label1" runat="server" CssClass="style1" 
           Text="اسم المستخدم أو كلمة المرور غير صحيحة" Font-Bold="True" 
           Font-Size="Larger" ForeColor="#CC3300" Visible="False"></asp:Label></center>
    </form>
</body>
</html>