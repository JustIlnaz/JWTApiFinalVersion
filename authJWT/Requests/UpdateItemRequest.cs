namespace authJWT.Requests
{
    public class UpdateItemRequest
    {
        public int Id { get; set; }
        public CreateItem Item { get; set; } = new CreateItem();
    }
}

