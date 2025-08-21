using Microsoft.Data.SqlClient;

namespace demoAPPAuthAPI.Controllers
{
    public class MiddleCheck
    {
        private readonly IConfiguration _configuration;

        public MiddleCheck(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public bool CheckEmailExists(string email)
        {
            using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                conn.Open();

                string query = "SELECT COUNT(*) FROM Users WHERE Email = @Email";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);

                    int count = (int)cmd.ExecuteScalar();  // returns first column of first row
                    return count > 0;
                }
            }
        }
    }

}
