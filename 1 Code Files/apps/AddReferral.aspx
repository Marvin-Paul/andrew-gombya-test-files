<%@ Page Title="Add Referral" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="AddReferral.aspx.cs" 


Inherits="AddReferral"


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

   <%-- UPGRADE NOTE (.NET 2.0 -> .NET 4.8): Replaced ajaxToolkit:ToolkitScriptManager (ASP.NET AJAX 1.0 / old AjaxControlToolkit) with standard asp:ScriptManager for .NET 4.8. --%>
   <asp:ScriptManager runat="Server" EnableScriptGlobalization="true"
        EnableScriptLocalization="true" ID="ScriptManager1" />

<table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
    <tr>
        <td style="vertical-align: top; text-align: center; padding-bottom: 15px; font-weight: bold; font-size: 16pt;">
            ADD / UPDATE REFERRAL</td>
    </tr>
    <tr>
        <td style="vertical-align: middle; text-align: center">
            <table border="0" cellpadding="0" style="width: 100%">
                <tr>
                    <td style="padding-right: 4px; padding-left: 1px; vertical-align: top; width: 50%;
                        text-align: center">
                        <table align="center" border="0" cellpadding="0" cellspacing="0" class="DataEntryFormTableNew Width85"
                            style="width: 60%">
                            <tr>
                                <td class="TableHeaderNew TableHeaderExtraNew DataEntryFormTableHeader" colspan="5"
                                    style="height: 25px">
                                    REFERRAL DETAILS</td>
                            </tr>
                            <tr>
                                <td class="DataEntryFormTableColumn1">
                                    &nbsp;</td>
                                <td class="DataEntryFormTableColumn2">
                                    Employee ID</td>
                                <td class="DataEntryFormTableColumn3">
                                    &nbsp;</td>
                                <td class="DataEntryFormTableColumn4">
                            <asp:TextBox ID="txtEmployeeID" runat="server" CssClass="DataEntryFormTableTextbox DataEntryFormTableTextboxWidth"
                             Font-Size="11pt" 
                                        Height="25px" Font-Bold="True" ></asp:TextBox>
                                        
                                        
                                         
                                        
                                        </td>
                                <td class="DataEntryFormTableColumn5" style="width: 3%">
                                    &nbsp;</td>
                            </tr>
                            <tr>
                                <td class="DataEntryFormTableColumn1">
                                    &nbsp;</td>
                                <td class="DataEntryFormTableColumn2">
                                    Employee Name</td>
                                <td class="DataEntryFormTableColumn3">
                                    &nbsp;</td>
                                <td class="DataEntryFormTableColumn4">
                                    <asp:DropDownList ID="cboEmployee" runat="server" 
                                        CssClass="DataEntryFormTableTextbox DataEntryFormTableTextboxWidth" 
                                        Height="25px" Font-Size="10pt" ondatabound="cboEmployee_DataBound">
                                    </asp:DropDownList>
                                </td>
                                <td class="DataEntryFormTableColumn5" style="width: 3%">
                                    &nbsp;</td>
                            </tr>
                            <tr>
                                <td class="DataEntryFormTableColumn1">
                                    &nbsp;</td>
                                <td class="DataEntryFormTableColumn2">
                                    Medical Personnel</td>
                                <td class="DataEntryFormTableColumn3">
                                    &nbsp;</td>
                                <td class="DataEntryFormTableColumn4">
                                    <asp:DropDownList ID="cboMedicalPersonnel" runat="server" 
                                        CssClass="DataEntryFormTableTextbox DataEntryFormTableTextboxWidth" 
                                        Height="25px" Font-Size="10pt" ondatabound="cboMedicalPersonnel_DataBound">
                                    </asp:DropDownList>
                                </td>
                                <td class="DataEntryFormTableColumn5" style="width: 3%">
                                    &nbsp;</td>
                            </tr>
                            <tr>
                                <td class="DataEntryFormTableColumn1">
                                    &nbsp;</td>
                                <td class="DataEntryFormTableColumn2">
                                    Date of Referal</td>
                                <td class="DataEntryFormTableColumn3">
                                    &nbsp;</td>
                                <td class="DataEntryFormTableColumn4">
                            <asp:TextBox ID="txtDate" runat="server" CssClass="DataEntryFormTableTextbox DataEntryFormTableTextboxWidth"
                             Font-Size="11pt" 
                                        Height="25px" Font-Bold="True" ></asp:TextBox>
                                        
                                         <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" 
                                                                             CssClass="MyCalendar" Enabled="True" Format="MMMM d, yyyy" 
                                                                             PopupPosition="TopLeft" TargetControlID="txtDate">
                                                                         </ajaxToolkit:CalendarExtender>
                                        
                                        
                                        </td>
                                <td class="DataEntryFormTableColumn5" style="width: 3%">
                                    &nbsp;</td>
                            </tr>
                            <tr>
                                <td class="DataEntryFormTableColumn1">
                                    &nbsp;</td>
                                <td class="DataEntryFormTableColumn2">
                                    Hospital</td>
                                <td class="DataEntryFormTableColumn3">
                                    &nbsp;</td>
                                <td class="DataEntryFormTableColumn4">
                                    <asp:DropDownList ID="cboHospital" runat="server" 
                                        CssClass="DataEntryFormTableTextbox DataEntryFormTableTextboxWidth" 
                                        Height="25px" Font-Size="10pt" ondatabound="cboHospital_DataBound">
                                    </asp:DropDownList>
                                </td>
                                <td class="DataEntryFormTableColumn5" style="width: 3%">
                                    &nbsp;</td>
                            </tr>
                            <tr>
                                <td class="DataEntryFormTableColumn1">
                                    &nbsp;</td>
                                <td class="DataEntryFormTableColumn2">
                                    severity of the complication</td>
                                <td class="DataEntryFormTableColumn3">
                                    &nbsp;</td>
                                <td class="DataEntryFormTableColumn4">
                                    <asp:DropDownList ID="cboSevere" runat="server" 
                                        CssClass="DataEntryFormTableTextbox DataEntryFormTableTextboxWidth" 
                                        Height="25px" Font-Size="10pt">
                                        <asp:ListItem Value="0">---- Select --------</asp:ListItem>
                                        <asp:ListItem>MILD</asp:ListItem>
                                        <asp:ListItem>MODERATE </asp:ListItem>
                                        <asp:ListItem>SEVERE</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td class="DataEntryFormTableColumn5" style="width: 3%">
                                    &nbsp;</td>
                            </tr>
                            </table>
                    </td>
                </tr>
            </table>
        </td>
    </tr>
    <tr>
        <td style="vertical-align: middle; text-align: center; padding-top: 30px; padding-bottom: 50px;">
            &nbsp;<asp:Button ID="btnSave" runat="server" 
                CssClass="DataEntryFormTableButtons" Font-Bold="True"
                Height="30px" OnClick="btnSave_Click" Text="SUBMIT" Width="150px" />
            &nbsp;&nbsp;&nbsp;&nbsp; &nbsp; &nbsp;
           
            </td>
    </tr>
    <tr>
        <td style="vertical-align: middle; padding-top: 30px; text-align: center">
           
            <asp:Label ID="lblcode" runat="server" Text="0" Visible="False"></asp:Label>
           
            <asp:Label ID="lblSave" runat="server" Text="save" Visible="False"></asp:Label>
        </td>
    </tr>
    </table>

</asp:Content>





