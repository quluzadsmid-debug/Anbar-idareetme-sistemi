using System.Configuration;
using System.Data.SqlClient;

namespace WarehouseApp.DataAccess
{
    public static class DbHelper
    {
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConfigurationManager.ConnectionStrings["WarehouseConn"].ConnectionString);
        }
    }
}