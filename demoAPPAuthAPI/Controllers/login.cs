using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Dapper;
using demoAPPAuthAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authorization;

namespace demoAPPAuthAPI.Controllers
{
    [Route("api/")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly MiddleCheck _userAuth;

        public LoginController(IConfiguration configuration, MiddleCheck userAuth)
        {
            _configuration = configuration;
            _userAuth = userAuth;
        }

        [HttpPost("Login")]
        public IActionResult Login([FromBody] LoginRequest loginRequest)
        {
            using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            var user = connection.QueryFirstOrDefault<Users>(
                "SELECT * FROM Users WHERE Email = @Email AND Password = @Password",
                new { loginRequest.Email, loginRequest.Password });

            if (user == null)
                return Unauthorized(new { message = "Invalid email or password" });





            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Name, user.Username)
                }),
                Expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configuration["Jwt:ExpireMinutes"])),
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            var jwtToken = tokenHandler.WriteToken(token);
            return Ok(new { username = user.Username, token = jwtToken });
        }

    
        [HttpGet("GetApi")]
        public IActionResult GetApi()
        {
            using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            var users = connection.Query<Users>("GetAllUsers", commandType: CommandType.StoredProcedure);
            return Ok(users);
        }
      
        [HttpDelete("DeleteUser/{id}")]
        public IActionResult DeleteUser(int id)
        {

            using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            var rows = connection.Execute("DELETE FROM Users WHERE UserId = @Id", new { Id = id });

            if (rows > 0)
                return Ok(new { message = "User deleted successfully" });

            return NotFound(new { message = "User not found" });
        }
       
        [HttpPut("UpdateUsername/{id}")]
        public IActionResult UpdateUsername(int id, [FromBody] UpdateUsernameDTO dto)
        {
            try
            {

                using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                var rows = connection.Execute(
                    "UPDATE Users SET Username = @Username WHERE UserId = @Id",
                    new { dto.Username, Id = id });

                if (rows > 0)
                    return Ok(new { message = "User updated successfully" });

                return NotFound(new { message = "User not found" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }


    
        [HttpPost("Register")]
        public IActionResult RegisterUser([FromBody] AddUsersDTO registerRequest)
        {

            using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            var userId = connection.ExecuteScalar<int>("[dbo].[RegisterUser]",
                new
                {
                    Email = registerRequest.Email,
                    Password = registerRequest.Password,
                    Username = registerRequest.Username,
                    Age = registerRequest.Age
                },
                commandType: CommandType.StoredProcedure
            );

            return Ok(new { message = "User registered successfully", userId });
        }
    }
}
