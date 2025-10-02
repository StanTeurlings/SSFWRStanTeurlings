using System.ComponentModel.DataAnnotations;

namespace SSFWRStanTeurlings.Models
{
    public class LoginModel
    {
        [Required]
        public string Number { get; set; }

        [Required]
        [UIHint("password")]
        public string Password { get; set; }

        public string ReturnUrl { get; set; } = "/";
    }
}
