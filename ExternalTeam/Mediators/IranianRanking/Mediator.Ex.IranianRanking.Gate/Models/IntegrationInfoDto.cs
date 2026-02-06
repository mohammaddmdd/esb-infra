namespace Mediator.Ex.IranianRanking.Gate.Models
{
    public class IntegrationInfoDto<T>
    {
        public string RequestId { get; set; }
        public string CorrelationId { get; set; }
        public string ReplyQueueName { get; set; }
        public T Data { get; set; }
    }
}