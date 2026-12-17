using System.Configuration;
using System.Data.SqlClient;

namespace QL_XetNghiem.DAL
{
    public static class Database
    {
        // Nơi gọi dùng using để giải phóng kết nối sau khi truy vấn.
        public static SqlConnection OpenConnection()
        {
            var settings = ConfigurationManager.ConnectionStrings["QL_XETNGHIEM"];
            if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
                throw new ConfigurationErrorsException("Thiếu chuỗi kết nối QL_XETNGHIEM trong App.config.");

            var connection = new SqlConnection(settings.ConnectionString);
            try
            {
                connection.Open();
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }
    }
}
