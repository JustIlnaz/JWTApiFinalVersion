namespace authJWT.Requests
{
    public class GetSalesReportRequest
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Period { get; set; } = "daily";
    }
}

