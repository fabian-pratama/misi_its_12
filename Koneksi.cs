using Microsoft.Data.SqlClient;

namespace WebApplication1
{
    public class Koneksi
    {
        private IConfiguration configuration;

        public Koneksi(IConfiguration _configuration)
        {
            configuration = _configuration;
        }

        public SqlConnection GetConnection()
        {
            SqlConnection connection = new SqlConnection(
                configuration.GetConnectionString("DefaultConnection")
                );
            return connection;
        }

    }
}
