using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Unit.Mediators.Cbi.Pichak.IssuerInquiry.Models
{
    public class ResponseTest
    {
        public string SayadId { get; set; }
        public string SerialNo { get; set; }
        public string SeriesNo { get; set; }
        public string FromIban { get; set; }
        public string Reason { get; set; }
        public string Amount { get; set; }
        public string DueDate { get; set; }
        public string Description { get; set; }
        public string BankCode { get; set; }
        public string BranchCode { get; set; }
        public string Currency { get; set; }
        public int ChequeType { get; set; }
        public int ChequeMedia { get; set; }
        public int ChequeStatus { get; set; }
        public int GuaranteeStatus { get; set; }
        public int BlockStatus { get; set; }
        public int Locked { get; set; }
        public string IssueDate { get; set; }
        public List<Receiver> Receivers { get; set; }
    }
    public class Receiver
    {
        public string Name { get; set; }
        public string ShahabId { get; set; }
        public string IdCode { get; set; }
        public int IdType { get; set; }
    }

    public interface IResponse
    {
    }

    public class FailedResponseTest : IResponse
    {
        public string errorMessage { get; set; }

        public string errorCode { get; set; }
    }

    public class FailedValidationResponseTest : IResponse
    {
        public Dictionary<string, string> errorMessage { get; set; }

        public string errorCode { get; set; }
    }
}
