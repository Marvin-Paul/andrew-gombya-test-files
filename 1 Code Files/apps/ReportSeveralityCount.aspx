<%@ Page Title="Report Severality Count" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="ReportSeveralityCount.aspx.cs"

 Inherits="ReportSeveralityCount"
 
 

 Culture="auto" 
UICulture="auto"  
EnableEventValidation ="false" %>

 <%-- UPGRADE NOTE (.NET 2.0 -> .NET 4.8): AjaxControlToolkit reference kept/expected for CalendarExtender; install a .NET 4.x-compatible AjaxControlToolkit package/version for this site. --%>
 <%@ Register 
 Assembly="AjaxControlToolkit" 
 Namespace="AjaxControlToolkit" 
 TagPrefix="ajaxToolkit" %>
 <%@ Import
  Namespace="System.Threading" %>



<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

 <%-- UPGRADE NOTE (.NET 2.0 -> .NET 4.8): Replaced ajaxToolkit:ToolkitScriptManager with standard asp:ScriptManager for .NET 4.8. --%>


 <asp:ScriptManager runat="Server" EnableScriptGlobalization="true" EnableScriptLocalization="true" ID="ScriptManager1" />

    <table align ="center" border="0" cellpadding="0" cellspacing="0" style="width: 100%">
        <tr>
            <td style="vertical-align: middle; text-align: left; padding-top: 5px;">
                <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                    <tr>
                        <td style="padding-bottom: 15px; vertical-align: top; text-align: center; font-weight: bold; font-size: 16pt;">
                            REPORT - SEVERALITY COUNT</td>
                    </tr>
                    <tr>
                        <td style="padding-bottom: 15px; vertical-align: top; text-align: center; font-weight: bold; font-size: 16pt;">
                            <table align ="center" cellpadding="0" cellspacing="0" 
                                
                                style="width: 80%; font-weight: bold; font-size: 11pt; font-family: cambria;" 
                                class="PageHeaderTable ">
                                <tr>
                                    <td style="vertical-align: middle; text-align: center; width: 25%">
                                        From-Date</td>
                                    <td style="vertical-align: middle; text-align: center; width: 25%">
                                        To-Date</td>
                                    <td style="vertical-align: middle; text-align: center; width: 25%">
                                    severity of the complication</td>
                                    <td style="vertical-align: middle; text-align: center; width: 25%">
                                        &nbsp;</td>
                                </tr>
                                <tr>
                                    <td style="vertical-align: middle; text-align: center; width: 25%">
                            <asp:TextBox ID="txtDateFrom" runat="server" CssClass="DataEntryFormTableTextbox DataEntryFormTableTextboxWidth"
                             Font-Size="11pt" 
                                        Height="25px" Font-Bold="True" ></asp:TextBox>
                                        
                                         <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" 
                                                                             CssClass="MyCalendar" Enabled="True" Format="MMMM d, yyyy" 
                                                                             PopupPosition="TopLeft" 
                                            TargetControlID="txtDateFrom">
                                                                         </ajaxToolkit:CalendarExtender>
                                        
                                        
                                        </td>
                                    <td style="vertical-align: middle; text-align: center; width: 25%">
                            <asp:TextBox ID="txtDateTo" runat="server" CssClass="DataEntryFormTableTextbox DataEntryFormTableTextboxWidth"
                             Font-Size="11pt" 
                                        Height="25px" Font-Bold="True" ></asp:TextBox>
                                        
                                         <ajaxToolkit:CalendarExtender ID="txtDateTo_CalendarExtender" runat="server" 
                                                                             CssClass="MyCalendar" Enabled="True" Format="MMMM d, yyyy" 
                                                                             PopupPosition="TopLeft" 
                                            TargetControlID="txtDateTo">
                                                                         </ajaxToolkit:CalendarExtender>
                                        
                                        
                                        </td>
                                    <td style="vertical-align: middle; text-align: center; width: 25%">
                                    <asp:DropDownList ID="cboSevere" runat="server" 
                                        CssClass="DataEntryFormTableTextbox DataEntryFormTableTextboxWidth" 
                                        Height="25px" Font-Size="10pt">
                                        <asp:ListItem Value="0">---- ALL  --------</asp:ListItem>
                                        <asp:ListItem>MILD</asp:ListItem>
                                        <asp:ListItem>MODERATE </asp:ListItem>
                                        <asp:ListItem>SEVERE</asp:ListItem>
                                    </asp:DropDownList>
                                    </td>
                                    <td style="vertical-align: middle; text-align: center; width: 25%">
                                        <asp:Button ID="btnSearch" runat="server" 
                CssClass="DataEntryFormTableButtons" Font-Bold="True"
                Height="30px" OnClick="btnSearch_Click" Text="SEARCH" Width="150px" />
                                    </td>
                                </tr>
                                <tr>
                                    <td style="vertical-align: middle; text-align: center; width: 25%">
                                        &nbsp;</td>
                                    <td style="vertical-align: middle; text-align: center; width: 25%">
                                        &nbsp;</td>
                                    <td style="vertical-align: middle; text-align: center; width: 25%">
                                        &nbsp;</td>
                                    <td style="vertical-align: middle; text-align: center; width: 25%">
                                        &nbsp;</td>
                                </tr>
                                <tr>
                                    <td style="vertical-align: middle; text-align: center; " colspan="4">
                                        <asp:RadioButtonList ID="rbnExport" runat="server" AutoPostBack="True" 
                                            OnSelectedIndexChanged="rbnExport_SelectedIndexChanged" 
                                            RepeatDirection="Horizontal" Visible="False" Width="85%">
                                            <asp:ListItem Value="1">Export To Excel</asp:ListItem>
                                            <asp:ListItem Value="2">Dont Export</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td style="vertical-align: top; text-align: center;">
                            <table align="center" 
                                
                                
                                
                                style="border-right: #b1b5b9 1px solid; border-top: #b1b5b9 1px solid;
                                border-left: #b1b5b9 1px solid; width: 60%; border-bottom: #b1b5b9 1px solid">
                                <tr>
                                    <td style="vertical-align: top; text-align: left">
                                    
                                        <asp:DataGrid ID="DataGrid1" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None"
                                            Width="100%" OnItemCommand="DataGrid1_ItemCommand" OnItemDataBound="DataGrid1_ItemDataBound">
                                            
                                            <ItemStyle CssClass="GridItemStyle GridRows" Font-Size ="10pt" />
                                            <AlternatingItemStyle CssClass="GridAlternatingItemStyle GridRows" Font-Size ="10pt" />
                                            <HeaderStyle CssClass="GridHeaderStyle" />
                                            <PagerStyle CssClass="GridPagerStyle" />
                                            
                                            <FooterStyle CssClass="GridFooterStyle" />
                                            <EditItemStyle CssClass="GridEditItemStyle" />
                                            <SelectedItemStyle CssClass="GridSelectedItemStyle" />
                                            <Columns>
                                            
                                            
                                       
                                                                                
                                              


                                
                                
                                            </Columns>
                                        </asp:DataGrid></td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
                    </td>
        </tr>
    </table>
    <br />
    
    
    
    
</asp:Content>





