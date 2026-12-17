using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;  
using System.Web; 
using System.Web.Security; 
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Data.Common;
using Microsoft.Practices.EnterpriseLibrary.Common;
using Microsoft.Practices.EnterpriseLibrary.Data;

public class dataaccess
{
    private Database SYSTEM_DB;
    private DbCommand mycommand;
    private DataTable returndetailsDataTable;

    public dataaccess()
    {
        try
        {
            SYSTEM_DB = DatabaseFactory.CreateDatabase("LOCALMACHINE");
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }



    public DataTable GetSetup(int ID)
    {
        try
        {
            mycommand = SYSTEM_DB.GetStoredProcCommand("GetSetup", ID);
            returndetailsDataTable = SYSTEM_DB.ExecuteDataSet(mycommand).Tables[0];
            return returndetailsDataTable;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable GetSetupTypes()
    {
        try
        {
            mycommand = SYSTEM_DB.GetStoredProcCommand("GetSetupType");
            returndetailsDataTable = SYSTEM_DB.ExecuteDataSet(mycommand).Tables[0];
            return returndetailsDataTable;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable GetSetupGrid(string SetType)
    {
        try
        {
            mycommand = SYSTEM_DB.GetStoredProcCommand("GetSetupGrid", SetType);
            returndetailsDataTable = SYSTEM_DB.ExecuteDataSet(mycommand).Tables[0];
            return returndetailsDataTable;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable GetItemCategories(string SetType)
    {
        try
        {
            mycommand = SYSTEM_DB.GetStoredProcCommand("GetItemCategories", SetType);
            returndetailsDataTable = SYSTEM_DB.ExecuteDataSet(mycommand).Tables[0];
            return returndetailsDataTable;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable GetGridReferals(DateTime datetime, DateTime FromDate, string severity)
    {
        try
        {
            mycommand = SYSTEM_DB.GetStoredProcCommand("GetGridReferals", datetime, FromDate, severity);
            returndetailsDataTable = SYSTEM_DB.ExecuteDataSet(mycommand).Tables[0];
            return returndetailsDataTable;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable GetGridSeveralityCount(DateTime datetime, DateTime FromDate, string severity)
    {
        try
        {
            mycommand = SYSTEM_DB.GetStoredProcCommand("GetGridSeveralityCount", datetime, FromDate, severity);
            returndetailsDataTable = SYSTEM_DB.ExecuteDataSet(mycommand).Tables[0];
            return returndetailsDataTable;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable GetReferrals(int serial)
    {
        try
        {
            mycommand = SYSTEM_DB.GetStoredProcCommand("GetReferrals", serial);
            returndetailsDataTable = SYSTEM_DB.ExecuteDataSet(mycommand).Tables[0];
            return returndetailsDataTable;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    // =============================================================================================================================================


    public void EditSetup(string SetUpName, string SetType, string Desc1, string Desc2, string Desc3, string Desc4, string Desc5, int ID)
    {
        try
        {
            mycommand = SYSTEM_DB.GetStoredProcCommand("EditSetup", SetUpName, SetType, Desc1, Desc2, Desc3, Desc4, Desc5, ID);
            SYSTEM_DB.ExecuteNonQuery(mycommand);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void SaveSetup(string SetUpName, string SetType, string Desc1, string Desc2, string Desc3, string Desc4, string Desc5)
    {
        try
        {
            mycommand = SYSTEM_DB.GetStoredProcCommand("SaveSetup", SetUpName, SetType, Desc1, Desc2, Desc3, Desc4, Desc5);
            SYSTEM_DB.ExecuteNonQuery(mycommand);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void SaveReferrals(string EmployeeID, string EmployeeName, string MedicalPersonnel, DateTime DateofReferal, string Hospital, string severityofthecomplication)
    {
        try
        {
            mycommand = SYSTEM_DB.GetStoredProcCommand("SaveReferrals", EmployeeID, EmployeeName, MedicalPersonnel, DateofReferal, Hospital, severityofthecomplication);
            SYSTEM_DB.ExecuteNonQuery(mycommand);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void EditReferrals(string EmployeeID, string EmployeeName, string MedicalPersonnel, DateTime DateofReferal, string Hospital, 
        string severityofthecomplication, int Serial)
    {
        try
        {
            mycommand = SYSTEM_DB.GetStoredProcCommand("EditReferrals", EmployeeID, EmployeeName, MedicalPersonnel, DateofReferal, Hospital, severityofthecomplication, Serial);
            SYSTEM_DB.ExecuteNonQuery(mycommand);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    



    // =============================================================================================================================================
    // =============================================================================================================================================
    // =============================================================================================================================================
    // =============================================================================================================================================



    

}