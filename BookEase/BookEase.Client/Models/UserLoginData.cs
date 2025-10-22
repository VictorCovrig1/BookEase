using System.ComponentModel.DataAnnotations;

namespace BookEase.Client.Models
{
    public class UserLoginData
    {
        [Required(ErrorMessage = "Email/Credentials field is required")]
        public string? Credentials { get; set; }

        [Required(ErrorMessage = "Password field is required")]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        public bool ShouldRememberCredentials { get; set; }
    }
}