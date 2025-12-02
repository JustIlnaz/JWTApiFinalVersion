namespace authJWT.Requests
{
    public class UpdateUserByIdRequest
    {
        public int Id { get; set; }
        public UpdateUserRequest User { get; set; } = new UpdateUserRequest();
    }
}

