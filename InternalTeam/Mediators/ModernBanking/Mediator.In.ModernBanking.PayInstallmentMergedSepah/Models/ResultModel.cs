using Mediator.In.ModernBanking.PayInstallmentMergedSepah.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.PayInstallmentMergedSepah.Models
{
    public class Result
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ErrorItem> ErrorList { get; set; }
        internal static string Create(Message message, SuccessResponseModel response = null, UnsuccessResponseModel UnsuccesResponse=null)
        {
            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                ResultData = ResultData.Set(response),
                ErrorList = ResultData.GenerateErrorListItem(UnsuccesResponse)
            }.ToJson();
        }
    }
}
