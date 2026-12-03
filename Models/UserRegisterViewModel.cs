using System.ComponentModel.DataAnnotations;
namespace IdentityEmail.Models
{
    public class UserRegisterViewModel
    {
        [Required(ErrorMessage = "Ad alanı zorunludur")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Soyad alanı zorunludur")]
        public string Surname { get; set; }
        [Required(ErrorMessage = "Email alanı zorunludur")]
        [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Kullanıcı adı alanı zorunludur")]
        public string Username { get; set; }
        [Required(ErrorMessage = "Şifre alanı zorunludur")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Required(ErrorMessage = "Şifre tekrar alanı zorunludur")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Şifreler eşleşmiyor")]
        public string ConfirmPassword { get; set; }
    }
}
 