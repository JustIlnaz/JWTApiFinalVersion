using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace authJWT.Models
{
    public class PaymentMethod
    {
        [Key]
        public int Id { get; set; }
        [StringLength(19, ErrorMessage = "Введен неверный формат")]
        public string CardNumber { get; set; } = string.Empty;
        [StringLength(5, ErrorMessage = "Введен неверный формат")]
        public string ExpiryDate { get; set; } = string.Empty;
        [StringLength(4, ErrorMessage = "Введен неверный формат")]
        public string CodeCVC { get; set; } = string.Empty;
        [ForeignKey("User")]
        public int UserId { get; set; }
        public virtual User User { get; set; }
    }
}