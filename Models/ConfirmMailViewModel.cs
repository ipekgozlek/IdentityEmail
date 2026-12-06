using System.ComponentModel.DataAnnotations;

namespace IdentityEmail.Models
{
    public class ConfirmMailViewModel
    {
        [Required(ErrorMessage = "Email alanı zorunludur")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Onay kodu alanı zorunludur")]
        public int? ConfirmCode { get; set; }
    }
}
