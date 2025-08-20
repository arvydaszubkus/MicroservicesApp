using Microsoft.AspNetCore.Mvc;

namespace UserService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private static readonly List<UserDto> Users = new()
        {
            new("alice", "Alice A."),
            new("bob", "Bob B."),
            new("charlie", "Charlie C.")
        };

        [HttpGet("{username}")]
        public IActionResult Get(string username)
        {
            var user = Users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
            if (user is null) return NotFound(new { Exists = false });
            return Ok(new { Exists = true, User = user });
        }
    }

    public record UserDto(string Username, string DisplayName);
}