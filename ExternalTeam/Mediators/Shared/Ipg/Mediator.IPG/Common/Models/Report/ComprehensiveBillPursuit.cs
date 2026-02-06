using System;

namespace Fanap.IPG.Common.Models.Report
{

    public class ComprehensiveBillReportModel
    {
        public string TransDate { get; set; }
        public string RefNumber { get; set; }
        public string SeqCounter { get; set; }
        public string BillId { get; set; }
        public string PayId { get; set; }
        public string Amount { get; set; }
        public string Terminal { get; set; }
        public bool IsSuccess { get; set; }
        public int ID { get; set; }
    }
    public class ComprehensiveChargeReportModel
    {
        public string TransDate { get; set; }
        public string RefNumber { get; set; }
        public string SeqCounter { get; set; }
        public string ChargeNumber { get; set; }
        public string SerialNumber { get; set; }
        public string ChargeAmount { get; set; }
        public string Operator { get; set; }
        public string Terminal { get; set; }
        public bool IsSuccess { get; set; }
        public int ID { get; set; }
    }

    public class ComprehensiveTopUpReportModel
    {
        public string TransDate { get; set; }
        public string RefNumber { get; set; }
        public string SeqCounter { get; set; }
        public string MobileNumber { get; set; }
        public string Operator { get; set; }
        public string ChargeAmount { get; set; }
        public string Terminal { get; set; }
        public bool IsSuccess { get; set; }
        public int ID { get; set; }
    }

    public class ComprehensiveTransferToCardReportModel
    {
        public string TransDate { get; set; }
        public string RefNumber { get; set; }
        public string SeqCounter { get; set; }
        public string SrcCardNumber { get; set; }
        public string DestCardNumber { get; set; }
        public string Amount { get; set; }
        public int Terminal { get; set; }
        public string DestinationCardHolder { get; set; }
        public string SrcCardDescription { get; set; }
        public string DestCardDescription { get; set; }
        public bool IsSuccess { get; set; }
        public int ID { get; set; }
    }

    public class ComprehensiveTransferToAccountReportModel
    {
        public string TransDate { get; set; }
        public string RefNumber { get; set; }
        public string SeqCounter { get; set; }
        public string SrcCardNumber { get; set; }
        public string DestAccountNumber { get; set; }
        public string Amount { get; set; }
        public int Terminal { get; set; }
        public string DestinationAccountHolder { get; set; }
        public string SrcCardDescription { get; set; }
        public string DestCardDescription { get; set; }
        public bool IsSuccess { get; set; }
        public int ID { get; set; }
    }

    public class ComprehensiveReportFilter
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string CardNumber { get; set; }
        public ulong LoadCard { get; set; }
        public string Pin2 { get; set; }
        public string Cvv2 { get; set; }
        public int ExpireMonth { get; set; }
        public int ExpireYear { get; set; }
        public SwitchReportType ReportType { get; set; }
    }


}
