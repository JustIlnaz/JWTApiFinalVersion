namespace authJWT.Requests
{
    public class UpdateOrderStatusRequest
    {
        public int Id { get; set; }
        public string StatusName { get; set; } = string.Empty;
    }
}

