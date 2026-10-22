namespace FlashSale.Api.Contracts
{
    public class GetAllUserResponse
    {
        public string Method { get; set; } = "";
        public int Count { get; set; }
        public long ElapsedMs { get; set; }
        public List<UserResponse> Users { get; set; } = [];
    }

    public class UserResponse
    {
        public long Id { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
