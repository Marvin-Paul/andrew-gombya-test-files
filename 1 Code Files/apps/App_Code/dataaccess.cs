using System;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;

public class dataaccess
{
    // UPGRADE NOTE (.NET 2.0 -> .NET 4.8):
    // Replaced legacy Enterprise Library 2.0 / ObjectBuilder data access with plain ADO.NET.
    // This removes the dependency on Microsoft.Practices.* assemblies that are not suitable for a 4.8 refresh.
    private readonly string _connectionString;

    public dataaccess()
    {
        try
        {
            // UPGRADE NOTE: kept the original connection string name ("LOCALMACHINE") for compatibility.
            ConnectionStringSettings cs = ConfigurationManager.ConnectionStrings["LOCALMACHINE"];
            if (cs == null || string.IsNullOrWhiteSpace(cs.ConnectionString))
            {
                throw new ConfigurationErrorsException("Connection string 'LOCALMACHINE' was not found in Web.config.");
            }

            _connectionString = cs.ConnectionString;
        }
        catch (Exception ex)
        {
            // UPGRADE NOTE: preserved existing throw style to minimize behavior changes during upgrade.
            throw ex;
        }
    }

    // UPGRADE NOTE: central ADO.NET helper for stored procedures returning a DataTable.
    private DataTable ExecuteDataTable(string procedureName, params object[] parameterValues)
    {
        try
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand(procedureName, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 60;
                AddParametersFromProcedure(connection, command, parameterValues);

                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    // UPGRADE NOTE: central ADO.NET helper for stored procedures that do not return result sets.
    private void ExecuteNonQuery(string procedureName, params object[] parameterValues)
    {
        try
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand(procedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 60;
                connection.Open();
                AddParametersFromProcedure(connection, command, parameterValues);
                command.ExecuteNonQuery();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    // UPGRADE NOTE: derives SQL parameter names/types from the stored procedure so existing method signatures remain unchanged.
    private static void AddParametersFromProcedure(SqlConnection connection, SqlCommand command, object[] parameterValues)
    {
        if (parameterValues == null || parameterValues.Length == 0)
        {
            return;
        }

        bool openedHere = false;
        if (connection.State != ConnectionState.Open)
        {
            connection.Open();
            openedHere = true;
        }

        try
        {
            SqlCommandBuilder.DeriveParameters(command);

            // SqlCommandBuilder includes the return-value parameter (@RETURN_VALUE); remove it before binding app values.
            if (command.Parameters.Count > 0 && command.Parameters[0].Direction == ParameterDirection.ReturnValue)
            {
                command.Parameters.RemoveAt(0);
            }

            if (command.Parameters.Count != parameterValues.Length)
            {
                throw new InvalidOperationException("Parameter count mismatch for stored procedure '" + command.CommandText + "'. Expected " + command.Parameters.Count + " but received " + parameterValues.Length + ".");
            }

            for (int i = 0; i < command.Parameters.Count; i++)
            {
                object value = parameterValues[i] ?? DBNull.Value;
                command.Parameters[i].Value = value;
            }
        }
        finally
        {
            // Keep connection open only when caller opened it for execution.
            if (openedHere && command.Connection != null && command.CommandType == CommandType.StoredProcedure && command.Transaction == null)
            {
                // Leave open state to caller; caller will dispose/close via using.
            }
        }
    }

    public DataTable GetSetup(int ID)
    {
        try
        {
            // UPGRADE NOTE: preserved stored procedure name and parameter order.
            return ExecuteDataTable("GetSetup", ID);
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
            return ExecuteDataTable("GetSetupType");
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
            return ExecuteDataTable("GetSetupGrid", SetType);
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
            return ExecuteDataTable("GetItemCategories", SetType);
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
            return ExecuteDataTable("GetGridReferals", datetime, FromDate, severity);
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
            return ExecuteDataTable("GetGridSeveralityCount", datetime, FromDate, severity);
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
            return ExecuteDataTable("GetReferrals", serial);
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
            ExecuteNonQuery("EditSetup", SetUpName, SetType, Desc1, Desc2, Desc3, Desc4, Desc5, ID);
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
            ExecuteNonQuery("SaveSetup", SetUpName, SetType, Desc1, Desc2, Desc3, Desc4, Desc5);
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
            ExecuteNonQuery("SaveReferrals", EmployeeID, EmployeeName, MedicalPersonnel, DateofReferal, Hospital, severityofthecomplication);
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
            ExecuteNonQuery("EditReferrals", EmployeeID, EmployeeName, MedicalPersonnel, DateofReferal, Hospital, severityofthecomplication, Serial);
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
