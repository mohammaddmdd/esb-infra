using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.IPG.ThidPartyPayment.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public ResultData ResultData { get; set; }

        public static Result Create(Response response, Message message)
        {
            var result = new Result()
            {
                IsSuccess = response.IsSuccess,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = response.IsSuccess ? SuccessResultData.Create(response) : UnsuccessResultData.Create(response)
            };
            return result;
        }
    }
}
