using System;
using System.Configuration;
using System.Data;
using System.Data.SQLite;

// UPGRADE NOTE (.NET 4.8 + SQLite):
// Data access rewritten from SQL Server stored procedures to a local SQLite database
// (App_Data\data.sqlite, served by System.Data.SQLite). The app now runs with no
// database server. All public method signatures are unchanged, so page code is untouched.
public class dataaccess
{
    private readonly string _connectionString;

    public dataaccess()
    {
        ConnectionStringSettings cs = ConfigurationManager.ConnectionStrings["ReferralsDatabase"];
        if (cs == null || string.IsNullOrWhiteSpace(cs.ConnectionString))
        {
            throw new ConfigurationErrorsException("Connection string 'ReferralsDatabase' was not found in Web.config.");
        }

        _connectionString = cs.ConnectionString;
    }

    // ---- private helpers ----

    private static SQLiteParameter P(string name, object value)
    {
        return new SQLiteParameter(name, value ?? (object)DBNull.Value);
    }

    // Dates are stored as text in the format 'yyyy-MM-dd HH:mm:ss' (converted from SQL Server datetime),
    // so range comparisons work as plain string comparisons.
    private static string FormatDate(DateTime value)
    {
        return value.ToString("yyyy-MM-dd HH:mm:ss");
    }

    private DataTable ExecuteQuery(string sql, params SQLiteParameter[] parameters)
    {
        using (SQLiteConnection connection = new SQLiteConnection(_connectionString))
        using (SQLiteCommand command = new SQLiteCommand(sql, connection))
        using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
        {
            command.CommandTimeout = 60;
            if (parameters != null && parameters.Length > 0) { command.Parameters.AddRange(parameters); }

            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }
    }

    private void ExecuteNonQuery(string sql, params SQLiteParameter[] parameters)
    {
        using (SQLiteConnection connection = new SQLiteConnection(_connectionString))
        using (SQLiteCommand command = new SQLiteCommand(sql, connection))
        {
            command.CommandTimeout = 60;
            if (parameters != null && parameters.Length > 0) { command.Parameters.AddRange(parameters); }
            connection.Open();
            command.ExecuteNonQuery();
        }
    }

    // ---- Database Get Methods ----

    public DataTable GetSetup(int ID)
    {
        return ExecuteQuery(
            "SELECT * FROM \"dbo.TblSystemSetup\" WHERE ID = @ID;",
            P("@ID", ID));
    }

    public DataTable GetSetupTypes()
    {
        return ExecuteQuery("SELECT DISTINCT SetType FROM \"dbo.TblSystemSetup\" ORDER BY SetType;");
    }

    public DataTable GetSetupGrid(string SetType)
    {
        return ExecuteQuery(
            "SELECT ID, SetUpName, SetType FROM \"dbo.TblSystemSetup\" WHERE SetType = @SetType ORDER BY CAST(ID AS INTEGER);",
            P("@SetType", SetType));
    }

    public DataTable GetItemCategories(string SetType)
    {
        return ExecuteQuery(
            "SELECT ID, SetupName FROM \"dbo.TblSystemSetup\" WHERE SetType = @SetType ORDER BY CAST(ID AS INTEGER);",
            P("@SetType", SetType));
    }

    public DataTable GetGridReferals(DateTime datetime, DateTime FromDate, string severity)
    {
        return ExecuteQuery(
            "SELECT r.Serial, r.EmployeeID, e.SetUpName AS EmployeeName, m.SetUpName AS MedicalPersonnel, " +
            "r.DateofReferal, h.SetUpName AS Hospital, r.severityofthecomplication " +
            "FROM \"dbo.TblReferrals\" r " +
            "LEFT JOIN \"dbo.TblSystemSetup\" e ON e.ID = r.EmployeeName " +
            "LEFT JOIN \"dbo.TblSystemSetup\" m ON m.ID = r.MedicalPersonnel " +
            "LEFT JOIN \"dbo.TblSystemSetup\" h ON h.ID = r.Hospital " +
            "WHERE r.DateofReferal >= @FromDate AND r.DateofReferal <= @ToDate " +
            "AND (@Severity = '0' OR r.severityofthecomplication = @Severity) " +
            "ORDER BY CAST(r.Serial AS INTEGER);",
            P("@FromDate", FormatDate(datetime)), P("@ToDate", FormatDate(FromDate)), P("@Severity", severity));
    }

    public DataTable GetGridSeveralityCount(DateTime datetime, DateTime FromDate, string severity)
    {
        return ExecuteQuery(
            "SELECT r.severityofthecomplication AS Severity, COUNT(*) AS [Number of Cases], " +
            "ROUND(100.0 * COUNT(*) / (SELECT COUNT(*) FROM \"dbo.TblReferrals\" " +
            "WHERE DateofReferal >= @FromDate AND DateofReferal <= @ToDate), 1) AS [Percentage (%)] " +
            "FROM \"dbo.TblReferrals\" r " +
            "WHERE r.DateofReferal >= @FromDate AND r.DateofReferal <= @ToDate " +
            "AND (@Severity = '0' OR r.severityofthecomplication = @Severity) " +
            "GROUP BY r.severityofthecomplication ORDER BY r.severityofthecomplication;",
            P("@FromDate", FormatDate(datetime)), P("@ToDate", FormatDate(FromDate)), P("@Severity", severity));
    }

    public DataTable GetReferrals(int serial)
    {
        return ExecuteQuery(
            "SELECT Serial, EmployeeID, EmployeeName, MedicalPersonnel, DateofReferal, Hospital, severityofthecomplication " +
            "FROM \"dbo.TblReferrals\" WHERE Serial = @Serial;",
            P("@Serial", serial));
    }

    // ---- Database Save Methods ----

    public void EditSetup(string SetUpName, string SetType, string Desc1, string Desc2, string Desc3, string Desc4, string Desc5, int ID)
    {
        ExecuteNonQuery(
            "UPDATE \"dbo.TblSystemSetup\" SET SetUpName = @SetUpName, SetType = @SetType, Desc1 = @Desc1, Desc2 = @Desc2, " +
            "Desc3 = @Desc3, Desc4 = @Desc4, Desc5 = @Desc5 WHERE ID = @ID;",
            P("@SetUpName", SetUpName), P("@SetType", SetType), P("@Desc1", Desc1), P("@Desc2", Desc2),
            P("@Desc3", Desc3), P("@Desc4", Desc4), P("@Desc5", Desc5), P("@ID", ID));
    }

    public void SaveSetup(string SetUpName, string SetType, string Desc1, string Desc2, string Desc3, string Desc4, string Desc5)
    {
        ExecuteNonQuery(
            "INSERT INTO \"dbo.TblSystemSetup\" (ID, SetUpName, SetType, Desc1, Desc2, Desc3, Desc4, Desc5) " +
            "SELECT COALESCE(MAX(CAST(ID AS INTEGER)), 0) + 1, @SetUpName, @SetType, @Desc1, @Desc2, @Desc3, @Desc4, @Desc5 " +
            "FROM \"dbo.TblSystemSetup\";",
            P("@SetUpName", SetUpName), P("@SetType", SetType), P("@Desc1", Desc1), P("@Desc2", Desc2),
            P("@Desc3", Desc3), P("@Desc4", Desc4), P("@Desc5", Desc5));
    }

    public void SaveReferrals(string EmployeeID, string EmployeeName, string MedicalPersonnel, DateTime DateofReferal, string Hospital, string severityofthecomplication)
    {
        ExecuteNonQuery(
            "INSERT INTO \"dbo.TblReferrals\" (Serial, EmployeeID, EmployeeName, MedicalPersonnel, DateofReferal, Hospital, severityofthecomplication) " +
            "SELECT COALESCE(MAX(CAST(Serial AS INTEGER)), 0) + 1, @EmployeeID, @EmployeeName, @MedicalPersonnel, @DateofReferal, @Hospital, @Severity " +
            "FROM \"dbo.TblReferrals\";",
            P("@EmployeeID", EmployeeID), P("@EmployeeName", EmployeeName), P("@MedicalPersonnel", MedicalPersonnel),
            P("@DateofReferal", FormatDate(DateofReferal)), P("@Hospital", Hospital), P("@Severity", severityofthecomplication));
    }

    public void EditReferrals(string EmployeeID, string EmployeeName, string MedicalPersonnel, DateTime DateofReferal, string Hospital,
        string severityofthecomplication, int Serial)
    {
        ExecuteNonQuery(
            "UPDATE \"dbo.TblReferrals\" SET EmployeeID = @EmployeeID, EmployeeName = @EmployeeName, MedicalPersonnel = @MedicalPersonnel, " +
            "DateofReferal = @DateofReferal, Hospital = @Hospital, severityofthecomplication = @Severity WHERE Serial = @Serial;",
            P("@EmployeeID", EmployeeID), P("@EmployeeName", EmployeeName), P("@MedicalPersonnel", MedicalPersonnel),
            P("@DateofReferal", FormatDate(DateofReferal)), P("@Hospital", Hospital), P("@Severity", severityofthecomplication),
            P("@Serial", Serial));
    }

    // =============================================================================================================================================
    // =============================================================================================================================================
    // =============================================================================================================================================
    // =============================================================================================================================================
}
