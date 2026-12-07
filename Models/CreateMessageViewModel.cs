using System.ComponentModel.DataAnnotations;

namespace IdentityEmail.Models
{
    public class CreateMessageViewModel
    {
        [Required(ErrorMessage = "Alıcı e-posta adresi zorunludur")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz")]
        public string ReceiverEmail { get; set; }
        [Required(ErrorMessage = "Konu zorunludur")]
        public string Subject { get; set; }
        [Required(ErrorMessage = "Mesaj içeriği zorunludur")]
        public string MessageDetail { get; set; }
        public int? DraftId { get; set; }
    }
}
