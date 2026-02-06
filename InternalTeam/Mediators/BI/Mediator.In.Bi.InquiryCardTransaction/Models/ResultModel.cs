using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Bi.InquiryCardTransaction.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<Result> ResultData { get; set; }
        public static string Set(bool isSuccess, string message, int rsCode, List<Report> responseModels = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = Result.Set(responseModels)
            }.ToJson();
        }
    }
    public class Result
    {
        public string TransactionDate { get; set; }
        public string TransactionTime { get; set; }
        public string CardNumber { get; set; }
        public string TransactionTypeName { get; set; }
        public string Amount { get; set; }
        public string BankAcquireName { get; set; }
        public string TerminalId { get; set; }
        public string SecondCardNumber { get; set; }
        public string TransactionSequenceCounter { get; set; }
        public string RefrenceId { get; set; }
        public string ResultName { get; set; }
        
        public static List<Result> Set(List<Report> responseModels)
        {
            return responseModels?.Select(x => new Result
            {
                TransactionDate = x.TRANSACTION_DATE,
                TransactionTime = x.TRANSACTION_TIME,
                CardNumber = x.CARD_NUMBER,
                TransactionTypeName = x.TRANSACTION_TYPE_NAME,
                Amount = x.AMOUNT,
                BankAcquireName = x.BANK_ACQ_NAME,
                TerminalId = x.TERMINAL_ID,
                SecondCardNumber = x.SECOUND_CARD_NUMBER,
                TransactionSequenceCounter = x.SRC_TRNSEQCNTR,
                RefrenceId = x.NETWORK_REF_ID,
                ResultName = x.RESULT_NAME,
               
            }).ToList();
        }
    }
}
