using System.ComponentModel.DataAnnotations;

namespace STAnovoPro.Models
{
    public class LoginModel
    {
        [Required(ErrorMessage = "El Usuario es Requerido")]
        public string Username { get; set; }
        [Required(ErrorMessage = "El Password es Requerido")]
        public string Password { get; set; }
    }
}
