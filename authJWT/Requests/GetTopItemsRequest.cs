namespace authJWT.Requests
{
    public class GetTopItemsRequest
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int Top { get; set; } = 10;
    }
}

