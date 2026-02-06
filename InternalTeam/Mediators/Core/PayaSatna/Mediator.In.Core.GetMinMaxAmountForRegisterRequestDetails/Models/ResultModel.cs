using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Core.GetMinMaxAmountForRegisterRequestDetails.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ErrorItem> ErrorList { get; set; }


        public static string Create(Message message, DispatcherMessage dispatcherMessage, ResponseModel responseModel = null)
        {

            //if (dispatcherMessage.GetExtraValue<List<ErrorItem>>("REQUEST-Mediator.In.Core.GetMinMaxAmountForRegisterRequestDetailsErrorLis") !=null)
            //{

            //}
            var errorList = dispatcherMessage.GetExtraValue<List<ErrorItem>>("REQUEST-Mediator.In.Core.GetMinMaxAmountForRegisterRequestDetailsErrorLis");               
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataModel.Create(responseModel), 
                ErrorList = errorList
            }.ToJson();
        }
    }
}
