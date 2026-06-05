using System.ComponentModel.DataAnnotations;

namespace NguyenDucTruong.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "UserName la bat buoc")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email la bat buoc")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ho ten la bat buoc")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Dia chi la bat buoc")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mat khau la bat buoc")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nhap lai mat khau")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Mat khau nhap lai khong khop")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
