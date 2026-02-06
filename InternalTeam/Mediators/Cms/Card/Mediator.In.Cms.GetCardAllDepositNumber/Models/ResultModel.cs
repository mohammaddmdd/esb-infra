using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Cms.GetCardAllDepositNumber.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }
        public static string Set(Message message, ResponseModel responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = responseModel == null ? null : ResultData.Set(responseModel),
            }.ToJson();
        }
    }
    public class ResultData
    {
        public List<string> SubsidiaryAccountNumber { get; set; }
        public string MainDepositNumber { get; set; }
        public static ResultData Set(ResponseModel responseModel)
        {
            return new ResultData
            {
                MainDepositNumber = responseModel.MainDepositNumber,
                SubsidiaryAccountNumber = responseModel.SubsidiaryAccountNumbers.String
            };
        }
    }
}
