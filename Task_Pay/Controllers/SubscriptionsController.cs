using Microsoft.AspNetCore.Mvc;
using PaymobSubscriptionTask.Services;

[ApiController]
[Route("api/[controller]")]
public class SubscriptionsController : ControllerBase
{
    private readonly PaymobService _service;

    public SubscriptionsController(PaymobService service)
    {
        _service = service;
    }

    // 1️⃣ GET TOKEN
    [HttpPost("auth")]
    public async Task<IActionResult> Auth()
    {
        var token = await _service.GetAuthTokenAsync();
        return Ok(new { token });
    }

    // 2️⃣ CREATE PLAN
    [HttpPost("create-plan")]
public async Task<IActionResult> CreatePlan()
{
    var token = "39qrz78z2ARx0xxExxlIqrs0orE_8sCaCYS3KnL6P31AmUJG"; // احرص على تجديده إذا انتهى
    var planId = await _service.CreateSubscriptionPlanAsync(
        token,
        "Monthly Plan",
        10000,
        "https://39qrz78z2.ngrok.io/webhook"); // الرابط العام من ngrok

    return Ok(new { plan_id = planId });
}


    // 3️⃣ CREATE SUBSCRIPTION
    [HttpPost("create-subscription")]
    public async Task<IActionResult> CreateSubscription(int planId)
    {
        var token = await _service.GetAuthTokenAsync();

        var link = await _service.CreateSubscriptionAsync(
            token,
            planId,
            "mahmoud",
            "adel",
            "mahmoudattalla2211@gmail.com",
            "201156022993");

        return Ok(new { payment_link = link });
    }
}