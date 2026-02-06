
using Mediator.Ex.SamaCheque.EstelmeCheque.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Ex.SamaCheque.EstelmeCheque.Models
{
    public class Result
    {
        public EndPointResult EndPointResponse { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public long RsCode { get; set; }

        public string ResultData { get; set; }

        public static Result Create(Response response, EndPointResult endPointResult, long rsCode)
        {
            if (response is null) return null;
            return new Result
            {

                IsSuccess = response.IsSuccess,
                Message = response.Message,
                RsCode = rsCode,
                ResultData = response.IsSuccess ? (response?.ResultData?.Cheques is null ? 0 : response.ResultData.Cheques.Count).ToString() : null,
                EndPointResponse = endPointResult
            };
        }
        public static Result CreateSuccess(EndPointResult endPointResult, Message message, long? resultData)
        {
            return new Result
            {

                IsSuccess = true,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = resultData.ToString(),
                EndPointResponse = endPointResult
            };
        }
    }
}
