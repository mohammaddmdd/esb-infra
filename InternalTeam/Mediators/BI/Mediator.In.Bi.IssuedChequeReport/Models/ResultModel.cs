using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Bi.IssuedChequeReport.Models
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
        public string ChequeNumber { get; set; }
        public string SayadSerialNumber { get; set; }
        public string ChequeAmount { get; set; }
        public string ChequeDate { get; set; }
        public string CurrencyName { get; set; }
        public string OwnerBankName { get; set; }
        public string OwnerBranchName { get; set; }
        public string OwnerBranchCode { get; set; }
        public string AcquireBankName { get; set; }
        public string AcquireBranchName { get; set; }
        public string AcquireBranchCode { get; set; }
        public string ChequeState { get; set; }
        public string ChequeDepositDate { get; set; }
        public string OwnerDepositNumber { get; set; }

        public static List<Result> Set(List<Report> responseModels)
        {
            return responseModels?.Select(x => new Result
            {
                ChequeNumber = x.CHEQUENUMBER,
                SayadSerialNumber = x.SAYADSERIALNUMBER,
                ChequeAmount = x.CHEQUEAMOUNT,
                ChequeDate = x.CHEQUEDATE,
                CurrencyName = x.CURRENCYNAME,
                OwnerBankName = x.OWNERBANKNAME,
                OwnerBranchName = x.OWNERBRANCHNAME,
                OwnerBranchCode = x.OWNERBRANCHCODE,    
                AcquireBankName = x.ACQUIREBANKNAME,
                AcquireBranchCode = x.ACQUIREBRANCHCODE,
                AcquireBranchName = x.ACQUIREBRANCHNAME,
                ChequeState = x.CHEQUESTATE,
                ChequeDepositDate = x.CHEQUEDEPOSITDATE,
                OwnerDepositNumber = x.OWNERDEPOSITNUMBER,
            }).ToList();
        }
    }
}
