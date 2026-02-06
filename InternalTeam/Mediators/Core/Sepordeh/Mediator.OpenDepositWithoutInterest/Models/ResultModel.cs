using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Xml.Serialization;

namespace Mediator.OpenDepositWithoutInterest.Models
{
    public class ResultModel
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TransactionDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DepositNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CurrentAmount { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CurrentWithdrawableAmount { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Iban { get; set; }

        public static string CreateSuccess(TransferMoneyReturnVO response, Message message)
        {
            return new ResultModel
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = true,
                TransactionDate = response.ResponseDateTime.Replace("-", " ").Substring(0, 19),
                DepositNumber = response.DepositNumber,
                CurrentAmount = response.CurrentAmount,
                CurrentWithdrawableAmount = response.CurrentWithdrawableAmount,
                Iban = response.Iban,
            }.ToJson();
        }

        public static string CreateFailed(Message message, bool isSuccess)
        {
            return new ResultModel
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = isSuccess
            }.ToJson();
        }
    }
    
     
}
