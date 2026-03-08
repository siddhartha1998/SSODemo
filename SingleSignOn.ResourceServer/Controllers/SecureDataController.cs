using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SingleSignOn.ResourceServer.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SecureDataController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        var customers = new[]
        {
            new { Id = 1, Name = "John Doe", Email = "john@example.com", Status = "Active" },
            new { Id = 2, Name = "Jane Smith", Email = "jane@example.com", Status = "Premium" },
            new { Id = 3, Name = "Robert Brown", Email = "robert@example.com", Status = "Pending" }
        };

        return Ok(new
        {
            Source = "Resource Server (Port 7118)",
            User = User.Identity?.Name,
            Data = customers,
            ServerTime = DateTime.UtcNow
        });
    }
}
