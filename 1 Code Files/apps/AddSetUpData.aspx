<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" 

AutoEventWireup="true" CodeFile="AddSetUpData.aspx.cs" Inherits="AddSetUp" 
Title="Add SetUp" 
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
    

   
    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
        <tr>
            <td style="vertical-align: top; width: 100%; height: 40px; text-align: left">
                
                    <table align="center" border="0" cellpadding="0" cellspacing="0" class="DataEntryFormTableNew Width85"
                        style="width: 60%">
                        <tr>
                            <td class="TableHeaderNew TableHeaderExtraNew DataEntryFormTableHeader" colspan="5">
                                <asp:Label ID="lblTitle" runat="server" Text="NEW SETUP ITEM"></asp:Label>
                            </td>
                        </tr>
                        <tr style="color: #000000">
                            <td class="DataEntryFormTableColumn1">
                            </td>
                            <td class="DataEntryFormTableColumn2">
                                SetUp Category</td>
                            <td class="DataEntryFormTableColumn3">
                            </td>
                            <td class="DataEntryFormTableColumn4">
                                <asp:DropDownList ID="cboSetupType" runat="server" CssClass="SystemDropdownListOthers2 DataEntryFormTableTextboxWidth"
                                    OnDataBound="cboSetupType_DataBound" Width="90%" Font-Bold="True">
                                </asp:DropDownList></td>
                            <td class="DataEntryFormTableColumn5">
                            </td>
                        </tr>
                        <tr style="color: #000000">
                            <td class="DataEntryFormTableColumn1">
                            </td>
                            <td class="DataEntryFormTableColumn2">
                                Item Name</td>
                            <td class="DataEntryFormTableColumn3">
                            </td>
                            <td class="DataEntryFormTableColumn4">
                                <asp:TextBox ID="txtName" runat="server" CssClass="DataEntryFormTableTextbox DataEntryFormTableTextboxWidth" Height="20px"></asp:TextBox>
                            </td>
                            <td class="DataEntryFormTableColumn5">
                                &nbsp;</td>
                        </tr>
                        <tr style="color: #000000">
                            <td class="DataEntryFormTableColumn1">
                            </td>
                            <td class="DataEntryFormTableColumn2">
                            </td>
                            <td class="DataEntryFormTableColumn3">
                            </td>
                            <td class="DataEntryFormTableColumn4" style="padding-bottom: 15px; padding-top: 30px">
                                <asp:Button ID="btnSave" runat="server" CssClass="DataEntryFormTableButtons" Font-Bold="True"
                                    Text="SAVE" Width="110px" OnClick="btnSave_Click" Height="25px" /></td>
                            <td class="DataEntryFormTableColumn5">
                            </td>
                        </tr>
                    </table>
                             
                                       
                </td>
        </tr>
        <tr>
            <td style="vertical-align: top; width: 100%; height: 20px; text-align: center">
                <asp:Label ID="lblCode" runat="server" Text="Label" Visible="False"></asp:Label></td>
        </tr>
    </table>

 <%-- UPGRADE NOTE (.NET 2.0 -> .NET 4.8): Replaced ajaxToolkit:ToolkitScriptManager with standard asp:ScriptManager for .NET 4.8. --%>


 <asp:ScriptManager runat="Server" EnablePartialRendering="true" ID="ScriptManager1" />
    &nbsp;
    <br />
    
        <script type ="text/javascript">
 
 function Comma(Num)
 {
       Num += '';
       Num = Num.replace(',' , '');Num = Num.replace(',' , '');Num = Num.replace(',' , '');
       Num = Num.replace(',' , '');Num = Num.replace(',' , '');Num = Num.replace(',' , '');
       x = Num.split('.');
       x1 = x[0];
       x2 = x.length > 1 ? '.' + x[1] : '';
       var rgx = /(\d+)(\d{3})/;
       while (rgx.test(x1))
       x1 = x1.replace(rgx, '$1' + ',' + '$2');
       return x1 + x2;
 } 
    
   </script> 
 

</asp:Content>




