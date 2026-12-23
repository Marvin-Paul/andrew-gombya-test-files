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

public partial class SETTINGS_Default : System.Web.UI.Page
{
    dataaccess dac = new dataaccess();
    Businesslogic bll = new Businesslogic();

    protected void Page_Load(object sender, EventArgs e)
    {
        lblmsg.Visible = false;

        try
        {
            if (IsPostBack == false)
            {

            }
        }
        catch (Exception ex)
        {
            lblmsg.CssClass = "app-message app-message-error";
            lblmsg.Visible = true;
            lblmsg.Text = "Sorry, something went wrong. Please try again, and if the problem continues contact support.";
        }
    }

    // ************************* REGION NUMBER ONE *************************

    #region CLASS METHODS


    // Business Logic Methods


    // Database Get Methods


    // Database Save Methods


    #endregion

    // *************************   END   *************************



    // ************************* REGION NUMBER TWO *************************

    #region CLASS EVENTS (ASP.NET CONTROL EVENTS)

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        try
        {
            Session["UserName"] = "admin";
            Response.Redirect("Home.aspx");
        }
        catch (Exception ex)
        {
            lblmsg.CssClass = "app-message app-message-error";
            lblmsg.Visible = true;
            lblmsg.Text = "Sorry, something went wrong. Please try again, and if the problem continues contact support.";
        }
    }

    #endregion

    // *************************   END   *************************
}
