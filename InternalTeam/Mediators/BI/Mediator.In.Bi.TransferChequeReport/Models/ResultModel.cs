using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Bi.TransferChequeReport.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<Result> ResultData { get; set; }

        public static string Set(Message message, List<Report> responseModels = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = Result.Set(responseModels)
            }.ToJson();
        }

        public class Result
        {
            public string CreditorDepositNumber { get; set; }
            public string OwnerDepositNumOrIban { get; set; }
            public string SayadSerialNumber { get; set; }
            public string CurrencyName { get; set; }
            public string ChequeDepositDate { get; set; }
            public string OwnerBranchCode { get; set; }
            public string OwnerBranchName { get; set; }
            public string OwnerBankName { get; set; }
            public string ChequeState { get; set; }
            public string ChequeAmount { get; set; }
            public string ChequeNumber { get; set; }
            public string ChequeDate { get; set; }
            public string ChequeType { get; set; }
            public string SettlementDate { get; set; }


            public static List<Result> Set(List<Report> responseModels)
            {
                return responseModels?.Select(item => new Result
                {
                    CreditorDepositNumber = item.CreditorDepositNumber,
                    OwnerDepositNumOrIban = item.OwnerDepositNumOrIban,
                    SayadSerialNumber = item.SayadSerialNumber,
                    CurrencyName = item.CurrencyName,
                    ChequeDepositDate = item.ChequeDepositDate,
                    OwnerBranchCode = item.OwnerBranchCode,
                    OwnerBranchName = item.OwnerBranchName,
                    OwnerBankName = item.OwnerBankName,
                    ChequeState = item.ChequeState,
                    ChequeAmount = item.ChequeAmount,
                    ChequeNumber = item.ChequeNumber,
                    ChequeDate = item.ChequeDate,
                    ChequeType = item.ChequeType,
                    SettlementDate = item.SettlementDate,
                }).ToList();
            }
        }
    }
}
