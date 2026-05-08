using System.Data.SqlClient;

namespace AirlinePhase2.Utils
{
    public static class DatabaseHelper
    {
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(@"Data Source=ALZAHDY2023\MSSQL;Initial Catalog=AirlineDB;Integrated Security=True");
        }
    }
}