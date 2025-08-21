namespace demoAPPAuthAPI.Models
{
    public class Users
    {
        public int UserId { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Username { get; set; }
        public int? Age { get; set; }
        public DateTime? CreatedAt { get; set; }
    }

    public class AddUsersDTO
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string Username { get; set; }
        public int? Age { get; set; }
    }

    public class LoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class UpdateUsernameDTO
    {
        public string Username { get; set; }
    }
}
