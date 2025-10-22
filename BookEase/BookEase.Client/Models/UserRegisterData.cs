using BookEase.Client.Helpers;
using System.ComponentModel.DataAnnotations;

namespace BookEase.Client.Models
{
    public class UserRegisterData
    {
        [Required(ErrorMessage = "First Name field is required")]
        public string? FirstName { get; set; }

        [Required(ErrorMessage = "Last Name field is required")]
        public string? LastName { get; set; }

        [Required(ErrorMessage = "Username field is required")]
        [Length(5, 20)]
        public string? Username { get; set; }

        [Required(ErrorMessage = "Email field is required")]
        [EmailAddress(ErrorMessage = "Email address is not valid")]
        public string? Email { get; set; }

        [Phone(ErrorMessage = "Phone number is not valid")]
        public string? PhoneNumber { get; set; }

        [Required(ErrorMessage = "Birth Date field is required")]
        [RestrictAgeValidator(ErrorMessage = "18 or more years old is required to use the app")]
        public DateTime BirthDate { get; set; }

        [Required(ErrorMessage = "Password field is required")]
        [DataType(DataType.Password)]
        [RegularExpression("^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[@$!%*?&])[A-Za-z\\d@$!%*?&]{8,}$", 
            ErrorMessage = "The password should contain at least one uppercase letter, one lowercase, one numeric value, one special character")]
        public string? Password { get; set; }

        [Required(ErrorMessage = "Confirm password field is required")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string? ConfirmPassword { get; set; }
    }
}
