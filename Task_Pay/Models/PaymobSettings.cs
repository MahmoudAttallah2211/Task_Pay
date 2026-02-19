namespace TASK_Pay.Models
{
    public class PaymobSettings
    {
        public string? ApiKey { get; set; }
        public int IntegrationId3DS { get; set; }
        public int IntegrationIdMOTO { get; set; }
        public string? BaseUrl { get; set; }
    }
}