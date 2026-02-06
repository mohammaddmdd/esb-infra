using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Hamyari.ChangeLoanRequestStatus.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ErrorItem> ErrorList { get; set; }


        public static string Create(Message message)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
            }.ToJson();
        }



        public static string CreateErrorResponse(string message, List<ErrorItem> response)
        {
            return new ResultModel
            {
                IsSuccess = false,
                Message = message,
                RsCode = 1038,
                ErrorList = response,
            }.ToJson();
        }
    }
}
