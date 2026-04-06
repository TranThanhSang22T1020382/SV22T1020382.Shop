using Microsoft.Data.SqlClient;

namespace SV22T1020382.DataLayers.SQLServer
{
    /// <summary>
    /// lớp cơ sở cài đặt các phép xử lí dữ liệu trên csdl SQL Server
    /// </summary>
    public abstract class BaseRepository
    {
        protected string _connectionString;
        /// <summary>
        /// ctor khởi tạo lớp cơ sở với chuỗi kết nối đến SQL Server
        /// </summary>
        /// <param name="connectionString"></param>
        public BaseRepository(string connectionString)
        {
            _connectionString = connectionString;
        }
        /// <summary>
        /// lấy đối tượng kết nối đến SQL Server
        /// </summary>
        /// <returns></returns>
        protected SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
