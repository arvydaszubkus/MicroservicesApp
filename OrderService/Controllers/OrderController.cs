using Microsoft.AspNetCore.Mvc;
using OrderService.Models; // <-- add this
using System.Net.Http.Json; // <-- needed for ReadFromJsonAsync

namespace OrderService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public OrderController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // Example: POST http://localhost:5002/api/order/create?username=alice&product=Laptop
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromQuery] string username, [FromQuery] string product)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(product))
                return BadRequest(new { Message = "username and product are required" });

            var client = _httpClientFactory.CreateClient("UserService");
            var response = await client.GetAsync($"/api/user/{Uri.EscapeDataString(username)}");

            if (!response.IsSuccessStatusCode)
            {
                return BadRequest(new { Message = $"User '{username}' not found" });
            }

            // Deserialize directly into DTO
            var userResponse = await response.Content.ReadFromJsonAsync<UserServiceResponse>();

            if (userResponse is null || !userResponse.Exists || userResponse.User is null)
            {
                return BadRequest(new { Message = $"User '{username}' not found" });
            }

            var result = new
            {
                Message = $"Order created for {username}",
                Product = product,
                UserInfo = userResponse.User
            };

            return Ok(result);
        }
    }
}
