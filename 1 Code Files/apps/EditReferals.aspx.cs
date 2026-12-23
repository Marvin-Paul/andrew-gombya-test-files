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

public partial class EditReferals : System.Web.UI.Page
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

            }
        }
        catch (Exception ex)
        {
            bll.Message(ex, Master, 1);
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


    private void GetReferrals()
    {
        DateTime FromDate = bll.Returnstartingdate(txtDateFrom.Text.Trim());
        DateTime ToDate = bll.Returnendingdate(txtDateTo.Text.Trim());

        DataGrid1.DataSource = dac.GetGridReferals(FromDate, ToDate, cboSevere.SelectedValue);
        DataGrid1.DataBind();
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
            GetReferrals();
        }
        catch (Exception ex)
        {
            bll.Message(ex, Master, 1);
        }
    }

    protected void DataGrid1_ItemCommand(object source, DataGridCommandEventArgs e)
    {
        try
        {
            // SQLite change: Serial is the first column of the grid now.
            string code = e.Item.Cells[0].Text;
            Response.Redirect("./AddReferral.aspx?transfereid=" + code, false);
        }
        catch (Exception ex)
        {
            bll.Message(ex, Master, 1);
        }
    }

    protected void DataGrid1_ItemDataBound(object sender, DataGridItemEventArgs e)
    {
        // SQLite change: hide the Serial column (first column).
        e.Item.Cells[0].Visible = false;
    }

    #endregion

    // *************************   END   *************************
}