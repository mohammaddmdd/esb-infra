using Mediator.Dgt.Switch.Bcp.BillCompanyInquiry.Helpers;
using Mediator.Dgt.Switch.Bcp.BillCompanyInquiry.Models.ResponseModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Switch.Bcp.BillCompanyInquiry.Models.ResultModels;

public class ResultBill
{
    public string BillId { get; set; }

    public string CompanyName { get; set; }

    public string CompanyNameEnglish { get; set; }

    public long? OrganizationType { get; set; }

    public long? CompanyCode { get; set; }

    public string TransactionDate { get; set; }

    public string TransactionTime { get; set; }

    public string TerminalCode { get; set; }

    public long? TerminalType { get; set; }

    public string TransactionSender { get; set; }

    public string Pan { get; set; }

    public string TransactionState { get; set; }

    public string ReverseState { get; set; }

    public string SettleDate { get; set; }

    public string PaymentId { get; set; }

    public decimal? Amount { get; set; }

    public string FileNumber { get; set; }

    public string Period { get; set; }

    public string ServiceTypeCode { get; set; }

    public static ResultBill Create(ResponseBill data, ILogger logger)
    {
        if (data == null)
            return null;

        return new ResultBill
        {
            Period = data.Period,
            Amount = data.Amount,
            BillId = data.BillId,
            CompanyCode = data.CompanyCode,
            CompanyName = data.CompanyName,
            CompanyNameEnglish = data.CompanyNameEnglish,
            FileNumber = data.FileNumber,
            OrganizationType = data.OrganizationType,
            Pan = data.Pan,
            PaymentId = data.PaymentId,
            ReverseState = data.ReverseState,
            ServiceTypeCode = data.ServiceTypeCode,
            TransactionSender = data.TransactionSender,
            SettleDate = data.SettleDate,
            TerminalCode = data.TerminalCode,
            TerminalType = data.TerminalType,
            TransactionDate = data.TransactionDate.ToCorrectDateFormat(logger),
            TransactionState = data.TransactionState,
            TransactionTime = data.TransactionTime.ToCorrectTimeFormat(logger)
        };
    }
}