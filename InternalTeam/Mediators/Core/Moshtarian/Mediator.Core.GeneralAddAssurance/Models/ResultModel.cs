using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Core.GeneralAddAssurance.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }


        public static string SetSuccess(Message message, string assuranceSerial)
        {
            return new ResultModel()
            {
                IsSuccess = true,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = new ResultDataModel()
                {
                    AssuranceSerial = assuranceSerial
                }
            }.ToJson();
        }

        public static string SetFailed(Message message, string errorMessage)
        {
            return new ResultModel()
            {
                IsSuccess = false,
                Message = errorMessage,
                RsCode = message.RsCode,
                
            }.ToJson();
        }
    }
}
