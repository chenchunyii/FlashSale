namespace FlashSale.Application.Dtos
{
    public class GetAllFirstNameResponseDto
    {
        public List<FirstNameDto> Names { get; set; } = [];
    }

    public class FirstNameDto
    {
        public string Name { get; set; } = "";
    }
}