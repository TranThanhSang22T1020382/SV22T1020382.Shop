using SV22T1020382.BusinessLayers;
using Microsoft.Data.SqlClient;

namespace SV22T1020382.Shop.AppCodes
{
    public static class DapperHelper
    {
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(Configuration.ConnectionString);
        }
    }
}
