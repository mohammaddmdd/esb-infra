using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.core.GenerateGroupPaymentFileSerial.Models
{
    public class ResultModel
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        public static string Create(Message message , string fileName= null)
        {
            return new ResultModel()
            {
                IsSuccess= message.RsCode == 1,
                Message = message.FaMessage, 
                RsCode = message.RsCode,    
                ResultData = ResultDataModel.Create(fileName)
            }.ToJson();
        }
    }
}
