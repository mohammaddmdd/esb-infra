using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Pol.CbiPayment.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public ResultData ResultData { get; set; }

        public static Result Set(Message message, Response response, string acceptanceDateTime)
        {
            if (message == null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = acceptanceDateTime == null ? ResultData.Set(response) : ResultDataIncludeAcceptanceDateTime.Set(response, acceptanceDateTime)
            };
        }
    }
}
