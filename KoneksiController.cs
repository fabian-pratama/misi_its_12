using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KoneksiController : Controller
    {
        private readonly Koneksi _koneksi;

        public KoneksiController(Koneksi koneksi)
        {
            _koneksi = koneksi;
        }

        [HttpGet("test")]

        public object Test()
        {
            var result = new
            {
                Status = 200,
                Message = "Koneksi Berhasil"
            };

            try
            {
                SqlConnection connection = _koneksi.GetConnection();
                connection.Open();
                connection.Close();

                return result;
            }
            catch (Exception e)
            {
                result = new
                {
                    Status = 500,
                    Message = "Koneksi Gagal: " + e.Message
                };
            }

            return result;

        }
    }
}
