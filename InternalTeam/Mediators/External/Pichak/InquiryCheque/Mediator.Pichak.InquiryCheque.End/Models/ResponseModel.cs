using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Pichak.InquiryCheque.End.Models
{
    public class ResultData
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public string SayadId { get; set; }
        public string BankCode { get; set; }
        public Result Result { get; set; }
    }

    public class Result
    {
        public string SerialNo { get; set; }
        public string SeriesNo { get; set; }
        public string FromIban { get; set; }
        public long Amount { get; set; }
        public string DueDate { get; set; }
        public string Description { get; set; }
        public string BankCode { get; set; }
        public string BranchCode { get; set; }
        public string Currency { get; set; }
        public string ChequeType { get; set; }
        public string ChequeMedia { get; set; }
        public string ChequeStatus { get; set; }
        public string GuaranteeStatus { get; set; }
        public string BlockStatus { get; set; }
        public string Locked { get; set; }
        public List<ChequeOwners> Holders { get; set; }
        public string RequestTraceId { get; set; }
        public string Reason { get; set; }
        public string LockerBankCode { get; set; }
        public string LockerBranchCode { get; set; }
        public List<Signer> Signers { get; set; }
        public string IssueDate { get; set; }
        public string ToIban { get; set; }

      
    }
    public class Signer
    {
        public string Name { get; set; }
        public string LegalStamp { get; set; }
    }

    public class ChequeOwners
    {
        public string Name { get; set; }
        public string IdCode { get; set; }
        public int IdType { get; set; }
    }

    
}
