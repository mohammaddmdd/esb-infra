using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Satna.SearchSatnaDetails.Aggregator.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public int? Count { get; set; }
        public List<ResponseDetails> ResultData { get; set; }

        public static string Create(Message message,int count, ResponseModel responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                Count = count,
                ResultData = responseModel?.ResultData
            }.ToJson();
        }
    }
}