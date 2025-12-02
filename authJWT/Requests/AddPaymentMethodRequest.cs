namespace authJWT.Requests
{
    public class AddPaymentMethodRequest
    {
        public string CardNumber { get; set; } = string.Empty;
        public string ExpiryDate { get; set; } = string.Empty;
        public string CodeCVC { get; set; } = string.Empty;
    }
}
