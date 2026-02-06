using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.ModernBanking.BeneficiaryAgents.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        internal static string SetFailed(Message message)
        {
            return new ResultModel()
            {
                IsSuccess = false,
                Message = message.FaMessage,
                RsCode = message.RsCode,
            }.ToJson();
        }

        internal static string SetSuccess(ResponseModel response, Message message)
        {
            return new ResultModel()
            {
                IsSuccess = true,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = new ResultData()
                {
                    AgentNationalCodes = response.AgentNationalCodes,
                }
            }.ToJson();
        }
    }
}
