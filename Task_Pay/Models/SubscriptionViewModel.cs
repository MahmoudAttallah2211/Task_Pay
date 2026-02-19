using System.Text.Json.Nodes;

namespace TASK_Pay.Models
{
    public class SubscriptionViewModel
    {
        public JsonNode? Plan { get; set; }
        public JsonNode? Subscription { get; set; }
        public JsonNode? Suspended { get; set; }
    }
}