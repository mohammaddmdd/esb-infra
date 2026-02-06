using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Pichak.InquiryCheque.Models
{
    public class Response
    {
        public string  requestTraceId { get; set; }
        public string sayadId { get; set; }
        public string branchCode { get; set; }
        public string bankCode { get; set; }
        public string amount { get; set; }
        public string dueDate { get; set; }
        public string description { get; set; }
        public string serialNo { get; set; }
        public string seriesNo { get; set; }
        public string fromIban { get; set; }
        public string reason { get; set; }
        public int currency { get; set; }
        public int chequeStatus { get; set; }
        public int chequeType { get; set; }
        public int chequeMedia { get; set; }
        public int guaranteeStatus { get; set; }
        public int blockStatus { get; set; }
        public int locked { get; set; }
        public List<PichakHolder> holders { get; set; }
        public List<PichakSigner> signers { get; set; }
        public string lockerBankCode { get; set; }
        public string lockerBranchCode { get; set; }
        public string issueDate { get; set; }
        public string toIban { get; set; }
    }

    public class PichakHolder
    {
        public string idCode { get; set; }
        public int idType { get; set; }
        public string name { get; set; }
    }

    public class PichakSigner
    {
        public string name { get; set; }
        public string legalStamp { get; set; }
    }

    public interface IResponse
    {
    }

    public class FailedResponse : IResponse
    {
        public string errorMessage { get; set; }

        public string errorCode { get; set; }
    }

    public class FailedValidationResponse : IResponse
    {
        public Dictionary<string, string> errorMessage { get; set; }

        public string errorCode { get; set; }
    }
}
