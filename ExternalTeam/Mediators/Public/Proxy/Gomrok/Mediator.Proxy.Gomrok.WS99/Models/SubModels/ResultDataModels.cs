namespace Mediator.Proxy.Gomrok.WS99.Models.SubModels;

public class ResultData
{
    public string TraceId { get; set; }

    public bool? InquiryResponse { get; set; }

    public string Description { get; set; }

    public string BankGuaranteeNo { get; set; }

    public string Warnings { get; set; }

    public string Message { get; set; }

    public static ResultData Create(NixResultData result)
    {
        if (result is null)
            return null;

        return new ResultData
        {
            TraceId = !string.IsNullOrWhiteSpace(result.TraceId) ? result.TraceId : string.Empty,
            Description = result.Description,
            BankGuaranteeNo = result.BankGuaranteeNo,
            InquiryResponse = result.InquiryResponse,
            Warnings = result.Warnings,
            Message = result.Message,
        };
    }
}