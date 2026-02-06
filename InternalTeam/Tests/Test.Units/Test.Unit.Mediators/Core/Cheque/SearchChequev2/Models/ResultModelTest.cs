using Newtonsoft.Json;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Core.Cheque.SearchChequev2.Models
{
    
    public class ResultModelTest  
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        
    }
    public class ResultDataModel
    {
        public string Count { get; set; }
        public List<ChequesInfo> ChequesInfo { get; set; }
        
    }

    public class ChequesInfo
    {
        public string CommitedDepositNumber { get; set; }
        public string ChequeNumber { get; set; }
        public string SayadSerialNumber { get; set; }
        public string Amount { get; set; }
        public CurrencyResult Currency { get; set; }
        public string Date { get; set; }
        public OwnerBankResult OwnerBank { get; set; }
        public OwnerBranchResult OwnerBranch { get; set; }
        public string AcquireDepositNumber { get; set; }
        public ChequeStateResult ChequeState { get; set; }
        public ChequeMediaTypeResult ChequeMediaType { get; set; }
        public ChequeTypeResult ChequeType { get; set; }
        public bool IsBlocked { get; set; }
        public bool IsResolvedNegativeEffect { get; set; }

    }

    public class CurrencyResult
    {
        public string SwiftCode { get; set; }
        public string Name { get; set; }
    }

    public class ChequeStateResult
    {
        public string Code { get; set; }
        public string Name { get; set; }

    }


    public class ChequeTypeResult
    {
        public string Code { get; set; }
        public string Name { get; set; }
    }

    public class ChequeMediaTypeResult
    {
        public string Code { get; set; }
        public string Name { get; set; }
    }

    public class OwnerBankResult
    {
        public string Code { get; set; }
        public string Name { get; set; }
    }

    public class OwnerBranchResult
    {
        public string Code { get; set; }
        public string SamCode { get; set; }
        public string Name { get; set; }
    }
}
