namespace Mediator.Proxy.Gomrok.WS97.Models.SubModels;

public class ResultData
{
    public string TraceId { get; set; }

    public bool? InquiryResponse { get; set; }

    public bool? Result { get; set; }

    public string Description { get; set; }

    public string FinancialCode { get; set; }

    public string BankGuaranteeNo { get; set; }

    public string Warnings { get; set; }

    public string Message { get; set; }

    public static ResultData Create(ResponseResultData result)
    {
        if (result is null)
            return null;

        return new ResultData
        {
            TraceId = !string.IsNullOrWhiteSpace(result.TraceId) ? result.TraceId : string.Empty,
            Warnings = !string.IsNullOrWhiteSpace(result.Warnings) ? result.Warnings : string.Empty,
            Description = !string.IsNullOrWhiteSpace(result.Description) ? result.Description : string.Empty,
            FinancialCode = !string.IsNullOrWhiteSpace(result.FinancialCode) ? result.FinancialCode : string.Empty,
            Message = !string.IsNullOrWhiteSpace(result.Message) ? result.Message : string.Empty,
            Result = result.Result != null ? result.Result : null,
            InquiryResponse = result.InquiryResponse,
            BankGuaranteeNo = result.BankGuaranteeNo,
        };
    }

}