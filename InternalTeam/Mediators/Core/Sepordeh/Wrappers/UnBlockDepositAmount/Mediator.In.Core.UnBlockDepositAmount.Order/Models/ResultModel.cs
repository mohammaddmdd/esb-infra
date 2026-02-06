using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.In.Core.UnBlockDepositAmount.Order.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TransactionDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ErrorItem> ErrorList { get; set; }
        public static string Set(ResponseModel response)
        {
            return new ResultModel
            {
                IsSuccess = response.IsSuccess,
                TransactionDate = response.ResultData?.Result?.CreationDate.ToPersianDateWithFormat("yyyy/MM/dd-HH:mm.ss.fff"),
                RsCode = response.RsCode,
                Message = response.Message,
                ErrorList = response.ErrorList
            }.ToJson();
        }
    }
}
