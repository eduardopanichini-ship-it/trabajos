<%@ Page Language="VB" AutoEventWireup="false" CodeFile="login.aspx.vb" Inherits="login" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Iniciar Sesion</title>
    <link href="css/reportes.css" rel="stylesheet" type="text/css" />	
    <link rel="stylesheet" href="/tutorials/css/lesson3_ex3.css" type="text/css" media="all" />
    <style type="text/css">

        .style1
        {
            width: 402px;
        }
    </style>
</head>
<body background="img/03.jpg" 
    
    style="background-attachment: fixed; background-repeat: no-repeat; background-position: 50% 70%; background-attachment: fixed; background-repeat: no-repeat;">
    <form id="form1" runat="server">
    <div align="center" style="text-align: center; width: 100%; height: 428px;">
        <table style="width: 100%; height: 100%;">
            <tr>
                <td>
                    &nbsp;</td>
                <td class="style1">
                    <br />
                    <br />
					<asp:Image ID="Image1" runat="server" Height="120px" 
                            ImageUrl="~/img/logo_bc.png" />
                    <br />
                    <br />
                </td>
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td>
                    &nbsp;</td>
                <td class="style1" style="color: #FFFFFF; font-size: 20px">
                    SISTEMA DE PAGOS TRANSPORTES </td>
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td>
                    &nbsp;</td>
                <td class="style1">
                    <table border="2" style="width: 15%; height: 71px">
                        <tr>
                            <td class="style1" style="border: medium double #FFFFFF; color: #FFFFFF;">
                                <table style="width: 101%;">
                                    <tr>
                                        <td>
                                            Empresa</td>
                                        <td>
                                            <asp:DropDownList ID="Cbo_Empresas" runat="server" AutoPostBack="True" 
                                                Height="24px" Width="241px">
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td style="border: medium double #FFFFFF; height: 135px; width: 318px; ">
                                <div class="transparente">
                                    <asp:Login ID="Login1" runat="server" BorderColor="White" BorderStyle="Double" 
                                        DestinationPageUrl="~/Default.aspx" ForeColor="White" Width="393px">
                                        <TextBoxStyle Width="100px" />
                                        <TitleTextStyle Height="20px" />
                                    </asp:Login>
                                    <br />
                                    &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp; <a href="http://web.bosquescautin.cl/erp/index.html" 
                                        style="color: #FFFFFF; font-weight: bold; font-size: 10pt; font-family: Verdana;" 
                                        target="_top">VOLVER A PAGINA PRINCIPAL<asp:Label ID="Lbl_IdEmpresa" 
                                        runat="server" ForeColor="#3333FF" Text="0" Visible="False"></asp:Label>
                                </div>
                                </a>
                            </td>
                        </tr>
                    </table>
                </td>
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td>
                    &nbsp;</td>
                <td class="style1">
                    &nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
        </table>
        <br />
        <br />
    </div>
    </form>
</body>
</html>
