using Microsoft.AspNetCore.Mvc;

namespace TASK_Pay.Controllers
{
    [Route("webhook")]
    [ApiController]
    public class WebhookController : ControllerBase
    {
        [HttpPost]
        public IActionResult Receive([FromBody] object payload)
        {
            Console.WriteLine("Webhook Received: " + payload.ToString());
            return Ok(new { status = "received" });
        }
    }
}