using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/orders")]
public class OrderController : ControllerBase
{
    [HttpPost]
    public IActionResult CreateOrder()
    {
        var emailService = new EmailService(); // ❌ acoplamento forte
        emailService.Send("Order created");

        return Ok("Order created");
    }
}

