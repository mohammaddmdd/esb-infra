using System;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Core.Inquiry.InquiaryFinalTrxStatusEnd.Models
{
    public class AsyncRequestReportResponseModel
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
        public DateTime TransactionDate { get; set; }
        public string TransactionId { get; set; }
        public string EndToEndId { get; set; }
        public string TransactionCode { get; set; }
    }
}
