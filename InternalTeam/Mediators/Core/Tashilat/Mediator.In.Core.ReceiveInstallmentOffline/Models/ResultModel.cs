using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Core.ReceiveInstallmentOffline.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }
        public static string Set(Message message,string transactionId,string transactionCode=null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData= ResultData.Set(transactionId,transactionCode)
            }.ToJson();
        }
    }
    public class ResultData
    {
        public string TransactionId { get; set; }
        public string TransactionCode { get; set; }
       public static ResultData Set(string transactionId, string transactionCode)
        {
            return string.IsNullOrEmpty(transactionCode)
                ? null
                : new ResultData
            {
                TransactionId = transactionId,
                TransactionCode = transactionCode
            };
        }

    }
}
