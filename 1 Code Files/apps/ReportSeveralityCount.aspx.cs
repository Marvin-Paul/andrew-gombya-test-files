using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

public partial class ReportSeveralityCount : System.Web.UI.Page
{
    dataaccess dac = new dataaccess();
    Businesslogic bll = new Businesslogic();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            bll.Message("", true, Master, 1, false);

            if (IsPostBack == false)
            {
                GetGridSeveralityCount();
            }
        }
        catch (Exception ex)
        {
            bll.Message(ex.Message, true, Master, 1, true);
        }
    }

    // ************************* REGION NUMBER ONE *************************

    #region CLASS METHODS


    // Business Logic Methods

    private void Message(string GetMessage, bool ColorRed)
    {
        Label msg = (Label)Master.FindControl("lblmsg");
        msg.Visible = true;
        if (ColorRed == true) { msg.ForeColor = System.Drawing.Color.Red; msg.Font.Bold = true; }
        else { msg.ForeColor = System.Drawing.Color.Blue; msg.Font.Bold = true; }
        msg.Text = "MESSAGE:  ............" + GetMessage + "............";
    }


    // Database Get Methods


    private void GetGridSeveralityCount()
    {
        DateTime FromDate = bll.Returnstartingdate(txtDateFrom.Text.Trim());
        DateTime ToDate = bll.Returnendingdate(txtDateTo.Text.Trim());

        DataTable dtGetGridSeveralityCount = dac.GetGridSeveralityCount(FromDate, ToDate, cboSevere.SelectedValue);
        DataGrid1.DataSource = dtGetGridSeveralityCount;
        DataGrid1.DataBind();

        Session["dt"] = dtGetGridSeveralityCount;
        if ((dtGetGridSeveralityCount.Rows.Count != 0))
        {
            rbnExport.Visible = true;
        }
        else
        {
            rbnExport.Visible = true;
        }
    }



    // Database Save Methods


    #endregion

    // *************************   END   *************************



    // ************************* REGION NUMBER TWO *************************

    #region CLASS EVENTS (ASP.NET CONTROL EVENTS)

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            GetGridSeveralityCount();
        }
        catch (Exception ex)
        {
            bll.Message(ex.Message, true, Master, 1, true);
        }
    }

    protected void DataGrid1_ItemCommand(object source, DataGridCommandEventArgs e)
    {
        try
        {

        }
        catch (Exception ex)
        {
            bll.Message(ex.Message, true, Master, 1, true);
        }
    }

    protected void DataGrid1_ItemDataBound(object sender, DataGridItemEventArgs e)
    {

    }

    protected void rbnExport_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (rbnExport.SelectedValue == "1")
            {
                DataTable dtexport = (DataTable)Session["dt"];
                int[] iColumns = { 0, 1, 2, };

                string Name = "REPORT - SEVERALITY COUNT";

                bll.ExportToExcell(dtexport, Name, iColumns);
            }
        }
        catch (Exception ex)
        {
            Message(ex.Message, true);
        }
    }

    #endregion

    // *************************   END   *************************
}