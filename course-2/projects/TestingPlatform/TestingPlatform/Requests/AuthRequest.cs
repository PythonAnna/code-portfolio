using System.ComponentModel.DataAnnotations;

namespace TestingPlatform.API.Requests
{
    public class AuthRequest
    {
        [Required]
        public string Login { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
