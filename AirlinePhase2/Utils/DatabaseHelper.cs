using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;

namespace AirlinePhase2.Utils
{
    public static class DatabaseHelper
    {
        public static SqlConnection GetConnection()
        {
            return new SqlConnection("Data Source=YOUSSEF\\SQLEXPRESS;Initial Catalog=AirlineDB;Integrated Security=SSPI");
        }
    }
}