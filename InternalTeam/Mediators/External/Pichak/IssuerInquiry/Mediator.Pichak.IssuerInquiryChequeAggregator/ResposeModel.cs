using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Pichak.IssuerInquiryChequeAggregator
{
    public class ItemResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public string BankCode { get; set; }
        public string SayadId { get; set; }
        public ResultData ResultData { get; set; }
    }
    public class ResultData
    {
        public string SayadId { get; set; }
        public string SerialNo { get; set; }
        public string SeriesNo { get; set; }
        public string FromIban { get; set; }
        public string Amount { get; set; }
        public string DueDate { get; set; }
        public string Description { get; set; }
        public string BankCode { get; set; }
        public string BranchCode { get; set; }
        public string Reason { get; set; }
        public string RequestTraceId { get; set; }
        public string Currency { get; set; }
        public int ChequeType { get; set; }
        public int ChequeMedia { get; set; }
        public int ChequeStatus { get; set; }
        public int GuaranteeStatus { get; set; }
        public int BlockStatus { get; set; }
        public int Locked { get; set; }
        public List<Receivers> Receivers { get; set; }
        public string IssueDate { get; set; }
    }
    public class Receivers
    {
        public string Name { get; set; }
        public string ShahabId { get; set; }
        public string IdCode { get; set; }
        public int IdType { get; set; }
    }
}
