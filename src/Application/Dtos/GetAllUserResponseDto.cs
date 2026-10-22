namespace FlashSale.Application.Dtos
{
    public class GetAllUserResponseDto
    {
        public List<UserDto> Users { get; set; } = [];
    }

    public class UserDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
