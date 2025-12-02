using System.ComponentModel.DataAnnotations;

namespace authJWT.Requests
{
    public class CreateCustomer
    {
        [Required]
        public string FullName { get; set; } 
        [Required]
        public string Email { get; set; } 
        [Required]
        public string Login_T{ get; set; }
        [Required]
        public string Password { get; set; } 
        [Required]
        public string Phone { get; set; } 
        [Required]
        public string AdressDelivery { get; set; } 
        [Required]
        
        public string CardNumber { get; set; } = string.Empty;
        [Required]
        public string ExpiryDate { get; set; } = string.Empty;
        [Required]
        public string CodeCVC { get; set; } = string.Empty;
    }
}
    