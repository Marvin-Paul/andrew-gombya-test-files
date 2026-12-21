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
        try
        {
            Label msg;
            if (ShowMessage == true)
            {
                if (Nesting == 1) { msg = (Label)M.FindControl("lblmsg"); } else { msg = (Label)M.Master.FindControl("lblmsg"); }
                msg.Visible = true;
                if (ColorRed == true) { msg.ForeColor = System.Drawing.Color.Red; msg.Font.Bold = true; }
                else { msg.ForeColor = System.Drawing.Color.Blue; msg.Font.Bold = true; }
                msg.Text = "MESSAGE:  ............" + GetMessage + "............";
            }
            else
            {
                if (Nesting == 1) { msg = (Label)M.FindControl("lblmsg"); } else { msg = (Label)M.Master.FindControl("lblmsg"); }
                msg.Visible = false;
                msg.Text = "";
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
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

