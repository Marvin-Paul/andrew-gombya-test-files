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

public partial class MasterPage : System.Web.UI.MasterPage
{
    dataaccess dac = new dataaccess();
    Businesslogic bll = new Businesslogic();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if ((Session["UserName"] == null))
            {
                Response.Redirect("Default.aspx");
            }

            Response.ExpiresAbsolute = DateTime.Now.AddDays(-1d);
            Response.Expires = -1500;
            Response.CacheControl = "no-cache";

            // Display Login Details......
            lblWelcome.Text = "WELCOME SYSTEM USER";

            DateTime theDate = DateTime.Now;
            string date = theDate.ToString("r");
            lblShiftDate.Text = date.Replace("00:00:00 GMT", "").Trim();

        }
        catch (NullReferenceException exe)
        {
            Response.Redirect("Default.aspx");
        }
        catch (Exception ex)
        {
            lblmsg.CssClass = "app-message app-message-error";
            lblmsg.Visible = true;
            lblmsg.Text = "Sorry, something went wrong. Please try again, and if the problem continues contact support.";
        }
    }

    protected void btnlogout_Click(object sender, EventArgs e)
    {
        try
        {
            Session["UserName"] = null;
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Default.aspx");
        }
        catch (Exception ex)
        {
            lblmsg.CssClass = "app-message app-message-error";
            lblmsg.Visible = true;
            lblmsg.Text = "Sorry, something went wrong. Please try again, and if the problem continues contact support.";
        }
    }

    protected void btnLink1_Click(object sender, EventArgs e)
    {
        Response.Redirect("AddReferral.aspx");
    }

    protected void btnLink2_Click(object sender, EventArgs e)
    {
        Response.Redirect("ViewReferals.aspx");
    }

    protected void btnLink3_Click(object sender, EventArgs e)
    {
        Response.Redirect("ReportSeveralityCount.aspx");
    }

    protected void btnLink4_Click(object sender, EventArgs e)
    {
        //Response.Redirect("AddSetUpData.aspx");
    }

    protected void btnLink5_Click(object sender, EventArgs e)
    {
        Response.Redirect("AddSetUpData.aspx");
    }

    protected void btnLink6_Click(object sender, EventArgs e)
    {
        Response.Redirect("ViewSetUpData.aspx"); 
    }

    protected void btnLink7_Click(object sender, EventArgs e)
    {
        Response.Redirect("EditReferals.aspx"); 
    }
}
