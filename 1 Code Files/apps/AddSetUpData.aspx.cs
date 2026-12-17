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

public partial class AddSetUp : System.Web.UI.Page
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

                if (Request.QueryString["transfereid"] != null)
                {
                    lblCode.Text = Request.QueryString["transfereid"].ToString();
                    LoadControls();
                }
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


    private void CallValidations()
    {
        if (cboSetupType.SelectedValue.Trim() == "0")
        {
            bll.Message("Select the Setup Type", true, Master, 1, true);
        }
        else if (txtName.Text.Trim() == "")
        {
            bll.Message("Enter the Item Name", true, Master, 1, true);
        }
        else
        {
            SaveData();
        }
    }

    private void ClearControls()
    {
        cboSetupType.SelectedIndex = -1;
        txtName.Text = "";
    }

    private void LoadControls()
    {
        DataTable dtGetSetup = dac.GetSetup(int.Parse(lblCode.Text.Trim()));

        foreach (DataRow dr in dtGetSetup.Rows)
        {
            cboSetupType.SelectedValue = dr["SetType"].ToString();
            txtName.Text = dr["SetUpName"].ToString();
        }
    }

    private void GetSetupTypes()
    {
        cboSetupType.DataSource = dac.GetSetupTypes();
        cboSetupType.DataTextField = "SetType";
        cboSetupType.DataValueField = "SetType";
        cboSetupType.DataBind();
    }

    // Database Save Methods

    private void SaveData()
    {

        if (Request.QueryString["transfereid"] != null)
        {
            dac.EditSetup(txtName.Text.Trim(), cboSetupType.SelectedValue, "", "", "", "", "", int.Parse(lblCode.Text.Trim()));
        }
        else
        {
            dac.SaveSetup(txtName.Text.Trim(), cboSetupType.SelectedValue, "", "", "", "", "");
        }

        ClearControls();
        bll.Message("Setup Saved Successfuylly", false, Master, 1, true);

    }


    #endregion

    // *************************   END   *************************



    // ************************* REGION NUMBER TWO *************************

    #region CLASS EVENTS (ASP.NET CONTROL EVENTS)

    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            CallValidations();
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

    #endregion

    // *************************   END   *************************

}
