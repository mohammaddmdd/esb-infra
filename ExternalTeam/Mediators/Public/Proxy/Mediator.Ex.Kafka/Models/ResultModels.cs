using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Proxy.Kafka.Models
{
    public class Result
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public static Result Create(Message message)
        {
            if (message == null) return null;
            return new Result
            {
                IsSuccess = true,
                RsCode = message.RsCode,
                Message = message.FaMessage
            };
        }
    }
}
