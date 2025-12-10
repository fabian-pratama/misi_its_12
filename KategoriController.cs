using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KategoriController : Controller
    {
        private readonly Koneksi _koneksi;

        public KategoriController(Koneksi koneksi)
        {
            _koneksi = koneksi;
        }

        [HttpGet("{id}")]

        public object GetSingleKategori(int id)
        {
            var result = new
            {
                Status = 200,
                Data = new
                {
                    id = 0,
                    Nama = ""
                }
            };

            SqlConnection conn = _koneksi.GetConnection();

            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Kategori WHERE Id = " + id, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    result = new
                    {
                        Status = 200,
                        Data = new
                        {
                            id = Convert.ToInt32(reader["Id"]),
                            Nama = reader["NamaKategori"].ToString()
                        }
                    };
                }
                return result;
            }
            catch (Exception e)
            {
                return new
                {
                    Status = 500,
                    Message = "Koneksi Gagal: " + e.Message

                };
                
            }
        }
    }
}
