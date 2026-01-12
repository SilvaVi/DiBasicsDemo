using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/orders")]
public class OrderController : ControllerBase
{
    private readonly IEmailService _emailService;

    public OrderController(IEmailService emailService)
    {
        _emailService = emailService;
    }

    [HttpPost]
    public IActionResult CreateOrder()
    {
        _emailService.Send("Order created");
        return Ok("Order created");
    }
}
