namespace authJWT.Requests
{
    public class UpdateShippingMethodRequest
    {
        public int Id { get; set; }
        public CreateShippingMethodRequest Method { get; set; } = new CreateShippingMethodRequest();
    }
}

