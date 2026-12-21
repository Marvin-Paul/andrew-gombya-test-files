<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" 
CodeFile="ViewSetUpData.aspx.cs" Inherits="ViewSetup" 

Title="View Setup"
Culture="auto" 
UICulture="auto"  
EnableEventValidation ="false" %>

 <%@ Register 
 Assembly="AjaxControlToolkit" 
 Namespace="AjaxControlToolkit" 
 TagPrefix="ajaxToolkit" %>
 <%@ Import
  Namespace="System.Threading" %>
  
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<%-- UPGRADE NOTE (.NET 2.0 -> .NET 4.8): Replaced ajaxToolkit:ToolkitScriptManager with standard asp:ScriptManager for .NET 4.8. --%>


<asp:ScriptManager runat="Server" EnableScriptGlobalization="true" EnableScriptLocalization="true" ID="ScriptManager1" />

        
    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
        <tr>
            <td>
                        <table align ="center" border="0" cellpadding="0" cellspacing="0" style="width: 85%">
                            <tr>
                                <td style="padding-bottom: 30px; vertical-align: top; text-align: center">
                                    <asp:DropDownList ID="cboSetupType" runat="server" AutoPostBack="True" CssClass="SystemDropdownListOthers2 DataEntryFormTableTextboxWidth"
                                        Font-Bold="True" OnDataBound="cboSetupType_DataBound" OnSelectedIndexChanged="cboSetupType_SelectedIndexChanged"
                                        Width="60%" Font-Size="12pt" Height="30px">
                                    </asp:DropDownList></td>
                            </tr>
                            <tr>
                                <td>
                        <table border="0" cellpadding="0" cellspacing="0" style="vertical-align: top; width: 100%;
                            text-align: left">
                            <tr>
                                <td style="height: 19px">
                <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                    <tr>
                        <td style="vertical-align: top; text-align: center;">
                            <table align="center" style="border-right: #b1b5b9 1px solid; border-top: #b1b5b9 1px solid;
                                border-left: #b1b5b9 1px solid; width: 100%; border-bottom: #b1b5b9 1px solid">
                                <tr>
                                    <td style="vertical-align: top; text-align: left; height: 202px;">
                                    
                                        <asp:DataGrid ID="DataGrid1" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None"
                                            Width="100%" AutoGenerateColumns="False" OnItemCommand="DataGrid1_ItemCommand" OnItemDataBound="DataGrid1_ItemDataBound">
                                            
                                            <ItemStyle CssClass="GridItemStyle GridRows" Font-Size = "11" />
                                            <AlternatingItemStyle CssClass="GridAlternatingItemStyle GridRows" Font-Size = "11" />
                                            <HeaderStyle CssClass="GridHeaderStyle" />
                                            <PagerStyle CssClass="GridPagerStyle" />
                                            
                                            <FooterStyle CssClass="GridFooterStyle" />
                                            <EditItemStyle CssClass="GridEditItemStyle" />
                                            <SelectedItemStyle CssClass="GridSelectedItemStyle" />
                                            <Columns>
                                     
                                        <asp:BoundColumn DataField="ID" HeaderText="ID">
                                </asp:BoundColumn>   
                                
                                  <asp:ButtonColumn CommandName="view" HeaderText="Select" Text="Edit Item">
                                                    <ItemStyle Width="15%" CssClass="GridButtonColumnItemStyle" Font-Bold ="true" Font-Size ="9" />
                                                </asp:ButtonColumn>   

                                 
                                <asp:BoundColumn DataField="SetUpName" HeaderText="SetUpName">
                                    <ItemStyle Width="50%" />
                                </asp:BoundColumn>
                                
                                <asp:BoundColumn DataField="SetType" HeaderText="SetType">
                                    <ItemStyle Width="50%" ForeColor ="Red" Font-Bold ="True" />
                                </asp:BoundColumn>
                                
                               
                                
                                
                                
                           
                                 
                                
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
                                </td>
                            </tr>
                        </table>
                    </td>
        </tr>
    
        <tr>
            <td style="vertical-align: middle; height: 25px; text-align: center">
                <asp:Label ID="lblCode" runat="server" Visible="False"></asp:Label>&nbsp;
            </td>
        </tr>
    </table>
    
    
    
    
</asp:Content>

