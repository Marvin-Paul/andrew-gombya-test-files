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

public partial class AddReferral : System.Web.UI.Page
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

                txtEmployeeID.Style["text-align"] = "center";
                txtDate.Style["text-align"] = "center";

                GetMedicalPersonel();
                GetEmployees();
                GetHospitals();

                if (Request.QueryString["transfereid"] != null)
                {
                    lblcode.Text = Request.QueryString["transfereid"].ToString();  
                    lblSave.Text = "edit";
                    LoadControls();
                }
                else
                {
                    lblSave.Text = "save";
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
    private void LoadControls()
    {
         // Get Referrals
        DataTable dtGetReferrals = dac.GetReferrals(int.Parse(lblcode.Text.Trim()));
        foreach (DataRow dr in dtGetReferrals.Rows)
        {
            txtEmployeeID.Text = dr["EmployeeID"].ToString();
            txtDate.Text = dr["DateofReferal"].ToString(); 
            cboHospital.SelectedValue = dr["Hospital"].ToString();
            cboEmployee.SelectedValue = dr["EmployeeName"].ToString();
            cboMedicalPersonnel.SelectedValue = dr["MedicalPersonnel"].ToString();
            cboSevere.SelectedValue = dr["severityofthecomplication"].ToString();
        }
    }

    private void GetEmployees()
    {
        cboEmployee.DataSource = dac.GetItemCategories("COMPANY-EMPLOYEE");
        cboEmployee.DataTextField = "SetupName";
        cboEmployee.DataValueField = "ID";
        cboEmployee.DataBind(); 
    }

    private void GetHospitals()
    {
        cboHospital.DataSource = dac.GetItemCategories("REFERAL-HOSPITALS");
        cboHospital.DataTextField = "SetupName";
        cboHospital.DataValueField = "ID";
        cboHospital.DataBind();
    }

    private void GetMedicalPersonel()
    {
        cboMedicalPersonnel.DataSource = dac.GetItemCategories("MEDICAL-PERSONNEL");
        cboMedicalPersonnel.DataTextField = "SetupName";
        cboMedicalPersonnel.DataValueField = "ID";
        cboMedicalPersonnel.DataBind();
    }

    private void CallValidations()
    {
        if (txtEmployeeID.Text.Trim() == "")
        {
            bll.Message("Please Enter the Employee ID", true, Master, 1, true); 
        }
        else if (txtDate.Text.Trim() == "")
        {
            bll.Message("Please Enter the Date", true, Master, 1, true); 
        }
        else if (cboEmployee.SelectedValue  == "0")
        {
            bll.Message("Please Select the Employee Name", true, Master, 1, true); 
        }
        else if (cboHospital.SelectedValue == "0")
        {
            bll.Message("Please Select the cboHospital", true, Master, 1, true);
        }
        else if (cboMedicalPersonnel.SelectedValue == "0")
        {
            bll.Message("Please Select the Medical-Personnel", true, Master, 1, true);
        }
        else if (cboSevere.SelectedValue == "0")
        {
            bll.Message("Please Select the severity of the complication ", true, Master, 1, true);
        }
        else
        {
            SaveData();
        }
    }

    // Database Get Methods



    // Database Save Methods

    private void SaveData()
    {
        if (lblSave.Text == "edit")
        {
            dac.EditReferrals(txtEmployeeID.Text.Trim(), cboEmployee.SelectedValue, cboMedicalPersonnel.SelectedValue, DateTime.Parse(txtDate.Text.Trim()),
                              cboHospital.Text.Trim(), cboSevere.SelectedValue, int.Parse(lblcode.Text.Trim()));
        }
        else
        {
            dac.SaveReferrals(txtEmployeeID.Text.Trim(), cboEmployee.SelectedValue, cboMedicalPersonnel.SelectedValue, DateTime.Parse(txtDate.Text.Trim()),
                              cboHospital.Text.Trim(), cboSevere.SelectedValue);
        }

        bll.Message("Referral Saved Successfuylly", false, Master, 1, true);

        lblSave.Text = "save";


        cboEmployee.SelectedIndex = -1;
        cboHospital.SelectedIndex = -1;
        cboSevere.SelectedIndex = -1;
        cboMedicalPersonnel.SelectedIndex = -1;
        txtDate.Text = "";
        txtEmployeeID.Text = "";
    }

    #endregion

    // *************************   END   *************************



    // ************************* REGION NUMBER TWO *************************

    #region CLASS EVENTS (ASP.NET CONTROL EVENTS)

    protected void DataGrid1_ItemDataBound(object sender, DataGridItemEventArgs e)
    {
        e.Item.Cells[1].Visible = false;
        e.Item.Cells[2].Visible = false;
    }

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

    #endregion

    // *************************   END   *************************
    protected void cboEmployee_DataBound(object sender, EventArgs e)
    {
        cboEmployee.Items.Insert(0, new ListItem("-- Select --", "0"));
    }

    protected void cboMedicalPersonnel_DataBound(object sender, EventArgs e)
    {
        cboMedicalPersonnel.Items.Insert(0, new ListItem("-- Select --", "0"));
    }

    protected void cboHospital_DataBound(object sender, EventArgs e)
    {
        cboHospital.Items.Insert(0, new ListItem("-- Select --", "0"));
    }
}