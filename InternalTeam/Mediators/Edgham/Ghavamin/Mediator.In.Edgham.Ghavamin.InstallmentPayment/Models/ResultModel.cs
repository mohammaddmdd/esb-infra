using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Edgham.Ghavamin.InstallmentPayment.Models
{
    public class BaseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
    }
    public class ResultModel : BaseModel
    {
        [JsonProperty(NullValueHandling =NullValueHandling.Ignore)]
        public string TransactionDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DocumentNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TransactionCode { get; set; }

        public static string Set(Message message, string documentNumber = null, string transactionCode = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                TransactionDate = DateTime.Now.Date.GetShamsiDateString().AddSlashToDateString() + " - " + DateTime.Now.ToString("hh:mm:ss"),
                DocumentNumber = documentNumber,
                TransactionCode = transactionCode
            }.ToJson();
        }

    }
        public class PureResultModel : BaseModel
    {
        public static string SetPureResult(Message message)
        {
            return new PureResultModel
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage,
               
            }.ToJson();
        }
    }
}
