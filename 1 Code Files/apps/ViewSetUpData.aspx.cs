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

public partial class ViewSetup : System.Web.UI.Page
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
                GetSetupTypes();
                DataGrid1.DataSource = dac.GetSetupGrid(cboSetupType.SelectedValue);
                DataGrid1.DataBind();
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
        if (ColorRed == true) { msg.ForeColor = System.Drawing.Color.Red; msg.Font.Bold = false; }
        else { msg.ForeColor = System.Drawing.Color.Blue; msg.Font.Bold = true; }
        msg.Text = "MESSAGE:  ............" + GetMessage + "............";
    }

    private void GetSetupTypes()
    {
        cboSetupType.DataSource = dac.GetSetupTypes();
        cboSetupType.DataTextField = "SetType";
        cboSetupType.DataValueField = "SetType";
        cboSetupType.DataBind();
    }

    // Database Get Methods



    // Database Save Methods


    #endregion

    // *************************   END   *************************



    // ************************* REGION NUMBER TWO *************************

    #region CLASS EVENTS (ASP.NET CONTROL EVENTS)

    protected void DataGrid1_ItemCommand(object source, DataGridCommandEventArgs e)
    {
        try
        {
            string code = e.Item.Cells[0].Text;

            if (e.CommandName == "view")
            {
                Response.Redirect("./AddSetUpData.aspx?transfereid=" + code, false);
            }
        }
        catch (Exception ex)
        {
            bll.Message(ex.Message, true, Master, 1, true);
        }
    }

    protected void cboSetupType_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DataGrid1.DataSource = dac.GetSetupGrid(cboSetupType.SelectedValue);
            DataGrid1.DataBind();
        }
        catch (Exception ex)
        {
            bll.Message(ex.Message, true, Master, 1, true);
        }
    }

    protected void cboSetupType_DataBound(object sender, EventArgs e)
    {
        cboSetupType.Items.Insert(0, new ListItem("-- Select --", "0"));
    }

    protected void DataGrid1_ItemDataBound(object sender, DataGridItemEventArgs e)
    {
        e.Item.Cells[0].Visible = false;
    }

    #endregion

    // *************************   END   *************************
    
}
