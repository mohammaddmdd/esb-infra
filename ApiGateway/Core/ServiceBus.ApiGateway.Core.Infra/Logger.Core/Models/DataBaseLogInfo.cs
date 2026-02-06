namespace ServiceBus.ApiGateway.Core.Infra.Logger.Core.Models
{
    public class DataBaseLogInfo
    {
        public string Action { get; set; }
        public int UserId { get; set; }
        public string Description { get; set; }
        public string Arguments { get; set; }
        public string Response { get; set; }
        public bool IsActionSuccess { get; set; }
        public double ResponseTime { get; set; }
    }
}