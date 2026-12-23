using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Net.Mail;
using System.IO;
using System.Text.RegularExpressions;
using RKLib.ExportData;

// UPGRADE NOTE (.NET 2.0 -> .NET 4.8): Reviewed for 4.8 compatibility; no framework-API changes required here, but this depends on RKLib.ExportData.dll in Bin (verify/replace if incompatible).
public class Businesslogic

{
    dataaccess dac = new dataaccess();

    public void Message(string GetMessage, bool ColorRed, MasterPage M, int Nesting, bool ShowMessage)
    {
        Label msg;
        if (Nesting == 1) { msg = (Label)M.FindControl("lblmsg"); } else { msg = (Label)M.Master.FindControl("lblmsg"); }

        if (msg == null) { return; }

        if (ShowMessage == true)
        {
            msg.Text = GetMessage;
            msg.CssClass = ColorRed ? "app-message app-message-error" : "app-message app-message-success";
            msg.Visible = true;
        }
        else
        {
            msg.Visible = false;
            msg.Text = "";
        }
    }

    // UPGRADE NOTE (.NET 4.8): friendly error handling - shows a user-safe message instead of
    // leaking raw exception text (connection strings, SQL errors, stack details) to the screen.
    public void Message(Exception ex, MasterPage M, int Nesting)
    {
        // TODO: log ex.ToString() to a log file / event log here.
        Message("Sorry, something went wrong while processing your request. Please try again, and if the problem continues contact support.", true, M, Nesting, true);
    }

    public DateTime Returnstartingdate(string date)
    {
        DateTime startingdate;

        if (date == "")
        {
            startingdate = DateTime.Parse("January 1, 1900");
        }
        else
        {
            startingdate = DateTime.Parse(date);
        }

        return startingdate;
    }

    public DateTime Returnendingdate(string date)
    {
        DateTime endingdate;

        if (date == "")
        {
            endingdate = DateTime.Parse("January 1, 3000");
        }
        else
        {
            endingdate = DateTime.Parse(date).AddDays(1);
        }

        return endingdate;
    }

    public string GetCurrentDate()
    {
        string month = DateTime.Now.ToString("MMMM");
        string year = DateTime.Now.Year.ToString();
        string dates = DateTime.Today.Day.ToString();
        string datevalue = month + " " + dates + ", " + year;
        return datevalue;
    }


    public void ExportToExcell(DataTable GridData, string DataName, int[] ColumnList)
    {
        DataTable dtexpo = null;
        if (GridData != null) { dtexpo = GridData; }

        if (dtexpo.Rows.Count != 0 || GridData == null)
        {
            //Specify the column list to export
            int[] iColumns = ColumnList;

            //Export the details of specified columns to Excel
            RKLib.ExportData.Export objExport = new RKLib.ExportData.Export();
            objExport.ExportDetails(dtexpo, iColumns, Export.ExportFormat.Excel, DataName + ".xls");
        }
    }

}

