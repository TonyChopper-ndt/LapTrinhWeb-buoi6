using System.ComponentModel.DataAnnotations;

namespace NguyenDucTruong.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "UserName hoac Email la bat buoc")]
        public string UserNameOrEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mat khau la bat buoc")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }
}
