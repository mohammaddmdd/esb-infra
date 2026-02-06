using System;
using System.Collections.Generic;

namespace Mediator.In.BTM.AsyncRequestReport.Models
{
    public class ResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public ReportResultDataModel ResultData { get; set; }
    }

    public class ReportResultDataModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ReportResultData> ResultData { get; set; }
    }

    public class ReportResultData
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public decimal Amount { get; set; }
        public string RecieverFullNam { get; set; }
        public string DestinationIban { get; set; }
        public string Description { get; set; }
        public string TransactionDate { get; set; }
        public string TransactionId { get; set; }
        public string EndToEndId { get; set; }
        public string TransactionCode { get; set; }
        public string TransactionKindStep { get; set; }
    }


    public class ResponseModelIssueDocument
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public ReportResultDataModelIssueDocument ResultData { get; set; }
    }
    public class ReportResultDataModelIssueDocument
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ReportResultDataIssueDocument> ResultData { get; set; }
    }

    public class ReportResultDataIssueDocument : ReportResultData
    {
        public string DocumentNumber { get; set; }
    }
}
