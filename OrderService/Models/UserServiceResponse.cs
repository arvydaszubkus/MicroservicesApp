namespace OrderService.Models
{
    public record UserDto(string Username, string DisplayName);

    public record UserServiceResponse(bool Exists, UserDto? User);
}
