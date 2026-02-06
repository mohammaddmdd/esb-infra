namespace Mediator.Ex.Nix.Gomrok.WS97.Models.SubModels;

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

    public static ResultData Create(string traceId, Response response)
    {
        if (response?.Result?.Data is null && string.IsNullOrWhiteSpace(traceId))
            return null;

        var data = response.Result.Data.Data;
        return new ResultData
        {
            FinancialCode = !string.IsNullOrWhiteSpace(data?.FinancialCode) ? data.FinancialCode : string.Empty,
            Description = !string.IsNullOrWhiteSpace(data?.Description) ? data.Description : string.Empty,
            InquiryResponse = data?.InquiryResponse != null ? data.InquiryResponse : false,
            TraceId = !string.IsNullOrWhiteSpace(traceId) ? traceId : string.Empty,
            Warnings = !string.IsNullOrWhiteSpace(response.Warnings) ? response.Warnings : string.Empty,
            Message = !string.IsNullOrWhiteSpace(response.Result.Data.ErrorMessage) ? response.Result.Data.ErrorMessage : string.Empty,
            Result = data?.Result != null ? data.Result : false,
            BankGuaranteeNo = data?.BankGuaranteeNo
        };
    }
}
