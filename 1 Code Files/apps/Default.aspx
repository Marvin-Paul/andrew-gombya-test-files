<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="SETTINGS_Default" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">

           <title> DEMO SYSTEM </title>
           

    
    <link href="Styles/css/GeneralStyles.css" rel="stylesheet" type="text/css" />
    

	
</head>
<body >
    <form id="form1" runat="server">
    <div>
    
    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
            <tr>
                <td style="vertical-align: top; text-align: center">
                    <table align="center" border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                        <tr>
                            <td style="vertical-align: top; text-align: center">
                                <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                    <tr>
                                        <td>
                                            <table border="0" cellpadding="0" cellspacing="0" style="background-image: url(Styles/images/bg213.png);
                                                width: 100%">
                                                <tr>
                                                    <td style="padding-right: 5px; padding-left: 5px; font-weight: bold; font-size: 16pt;
                                                        padding-bottom: 2px; vertical-align: top; width: 35%; padding-top: 2px; font-style: italic;
                                                        text-align: left">
                                                        <asp:Label ID="lblCompanyName0" runat="server">XYZ COMPANY</asp:Label></td>
                                                    <td style="padding-right: 5px; padding-left: 5px; font-weight: bold; font-size: 14pt;
                                                        padding-bottom: 5px; vertical-align: top; width: 2px; padding-top: 5px; border-bottom: ghostwhite 1px solid;
                                                        background-color: ghostwhite; text-align: left">
                                                    </td>
                                                    <td style="padding-right: 10px; padding-left: 10px; font-weight: bold; font-size: 19pt;
                                                        padding-bottom: 2px; vertical-align: top; width: 65%; padding-top: 2px; text-align: left">
                                                        <asp:Label ID="lblCompanyName" runat="server">REFERALS MANAGEMENT SYSTEM</asp:Label></td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="vertical-align: top; text-align: center; background-color: #f8f8ff;">
                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                <tr>
                                                    <td style="height: 7px">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                                                            <asp:Label ID="lblmsg" runat="server" CssClass="logoutbutton" Font-Bold="True" ForeColor="Red"
                                                                                                Text="SYSTEM ERROR..................Cannot Connect to Remote Database....................."
                                                                                                Visible="False" Font-Names="Cambria" Font-Size="12pt"></asp:Label></td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 8px">
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="vertical-align: top; height: 20px; text-align: center">
                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                <tr>
                                                    <td style="background-image: url(Styles/images/bg7.png); vertical-align: top; height: 10px;
                                                        background-color: transparent; text-align: center">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="background-image: url(Styles/images/bg7.png); vertical-align: top; background-color: transparent;
                                                        text-align: center">
                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 98%">
                                                            <tr>
                                                                <td style="vertical-align: top; width: 15%; text-align: center">
                                                                    <table border="0" cellpadding="0" cellspacing="0" class="MenuTable" style="width: 100%">
                                                                        <tr>
                                                                            <td colspan="2" style="padding-bottom: 5px; vertical-align: top; text-align: left">
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                                <td style="vertical-align: top; width: 85%; text-align: center">
                                                                    <table border="0" cellpadding="0" cellspacing="0" style="height: 300px;" class="loggedInMainTable loggedInMainTable2">
                                                                        <tr>
                                                                            <td style="vertical-align: top; width: 100%; text-align: left">
                                                                                <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                                    <tr>
                                                                                        <td style="padding-bottom: 10px; vertical-align: top; text-align: center">
                                                                                            </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td style="padding-bottom: 55px; vertical-align: top; text-align: center">
                                                                                            <table align="center" border="0" cellpadding="0" cellspacing="0" style="vertical-align: top;
                                                                                                width: 30%; text-align: left">
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <table border="0" cellpadding="0" cellspacing="0" class="ThirdTableRow5_FirstTableColumn3_FirstTable">
                                                                                                            <tr>
                                                                                                                <td class="ThirdTableRow5_FirstTableColumn3_FirstTableRow">
                                                                                                                    <table border="0" cellpadding="0" cellspacing="0" class="ThirdTableRow5_FirstTableColumn3_FirstTableSecondTable">
                                                                                                                        <tr>
                                                                                                                            <td class="ThirdTableRow5_FirstTableColumn3_FirstTableSecondTableCol1">
                                                                                                                            </td>
                                                                                                                        </tr>
                                                                                                                        <tr>
                                                                                                                            <td class="ThirdTableRow5_FirstTableColumn3_FirstTableSecondTableCol2">
                                                                                                                                <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                                                                                    <tr>
                                                                                                                                        <td style="width: 2%; height: 16px">
                                                                                                                                        </td>
                                                                                                                                        <td style="vertical-align: top; width: 98%; height: 16px; text-align: center">
                                                                                                                                            START-PAGE</td>
                                                                                                                                    </tr>
                                                                                                                                </table>
                                                                                                                            </td>
                                                                                                                        </tr>
                                                                                                                        <tr>
                                                                                                                            <td class="ThirdTableRow5_FirstTableColumn3_FirstTableSecondTableCol3">
                                                                                                                            </td>
                                                                                                                        </tr>
                                                                                                                        <tr>
                                                                                                                            <td class="ThirdTableRow5_FirstTableColumn3_FirstTableSecondTableCol4">
                                                                                                                            </td>
                                                                                                                        </tr>
                                                                                                                        <tr>
                                                                                                                            <td class="ThirdTableRow5_FirstTableColumn3_FirstTableSecondTableCol5">
                                                                                                                                <table border="0" cellpadding="0" cellspacing="0" class="ThirdTableRow5_FirstTableColumn3_FirstTableSecondTableCol5Table">
                                                                                                                                    <tr>
                                                                                                                                        <td class="ThirdTableRow5_FirstTableColumn3_FirstTableSecondTableCol5TableSeparator"
                                                                                                                                            colspan="3">
                                                                                                                                        </td>
                                                                                                                                    </tr>
                                                                                                                                    <tr>
                                                                                                                                        <td class="ThirdTableRow5_FirstTableColumn3_FirstTableSecondTableCol5TableCol1">
                                                                                                                                        </td>
                                                                                                                                        <td class="ThirdTableRow5_FirstTableColumn3_FirstTableSecondTableCol5TableCol2">
                                                                                                                                            &nbsp;</td>
                                                                                                                                        <td class="ThirdTableRow5_FirstTableColumn3_FirstTableSecondTableCol5TableCol3">
                                                                                                                                            &nbsp;</td>
                                                                                                                                    </tr>
                                                                                                                                    <tr>
                                                                                                                                        <td class="ThirdTableRow5_FirstTableColumn3_FirstTableSecondTableCol5TableSeparator"
                                                                                                                                            colspan="3" style="height: 2px">
                                                                                                                                        </td>
                                                                                                                                    </tr>
                                                                                                                                    <tr>
                                                                                                                                        <td class="ThirdTableRow5_FirstTableColumn3_FirstTableSecondTableCol5TableCol1" 
                                                                                                                                            colspan="3" style="text-align: center">
                                                                                                                                            <asp:Button ID="btnLogin" runat="server" CssClass="DataEntryFormTableButtons" Font-Bold="True"
                                                                                                                                                Height="45px" OnClick="btnLogin_Click" Text="START SYSTEM DEMO" 
                                                                                                                                                Width="75%" Font-Size="12pt" />
                                                                                                                                        </td>
                                                                                                                                    </tr>
                                                                                                                                    <tr>
                                                                                                                                        <td class="ThirdTableRow5_FirstTableColumn3_FirstTableSecondTableCol5TableCol1">
                                                                                                                                        </td>
                                                                                                                                        <td class="ThirdTableRow5_FirstTableColumn3_FirstTableSecondTableCol5TableCol2">
                                                                                                                                        </td>
                                                                                                                                        <td class="ThirdTableRow5_FirstTableColumn3_FirstTableSecondTableCol5TableCol3" style="padding-top: 25px">
                                                                                                                                            &nbsp;</td>
                                                                                                                                    </tr>
                                                                                                                                    <tr>
                                                                                                                                        <td class="ThirdTableRow5_FirstTableColumn3_FirstTableSecondTableCol5TableSeparator"
                                                                                                                                            colspan="3">
                                                                                                                                        </td>
                                                                                                                                    </tr>
                                                                                                                                    <tr>
                                                                                                                                        <td class="ThirdTableRow5_FirstTableColumn3_FirstTableSecondTableCol5TableSeparator"
                                                                                                                                            colspan="3">
                                                                                                                                        </td>
                                                                                                                                    </tr>
                                                                                                                                    <tr>
                                                                                                                                        <td class="ThirdTableRow5_FirstTableColumn3_FirstTableSecondTableCol5TableSeparator"
                                                                                                                                            colspan="3">
                                                                                                                                        </td>
                                                                                                                                    </tr>
                                                                                                                                </table>
                                                                                                                            </td>
                                                                                                                        </tr>
                                                                                                                    </table>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                        </table>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td class="Hysys" style="padding-bottom: 5px; vertical-align: top; height: 5px; text-align: center">
                                                                                            </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td class="Hysys Hysys2" style="padding-bottom: 5px; vertical-align: top; height: 5px;
                                                                                            text-align: center">
                                                                                            </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td colspan="2" style="vertical-align: top; height: 20px; text-align: center">
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    
    </div>
    </form>
</body>
</html>
