namespace Mediator.Proxy.Gomrok.WS94.Models.SubModels;

public class ResultData
{
    public string TraceId { get; set; }

    public bool? Result { get; set; }

    public string Description { get; set; }

    public string PayeeAccountNumber { get; set; }

    public string FinancialCode { get; set; }

    public string Warnings { get; set; }

    public string Message { get; set; }

    public static ResultData Create(NixResultData result)
    {
        if (result is null) 
            return null;

        return new ResultData
        {
            TraceId = result.TraceId,
            Description = result.Description,
            FinancialCode = result.FinancialCode,
            Warnings = result.Warnings,
            Message = result.Message,
            PayeeAccountNumber = result.PayeeAccountNumber,
            Result = result.Result
        };
    }
    public static ResultData Create(SitadResultData result)
    {
        if (result is null) 
            return null;

        return new ResultData
        {
            TraceId = string.Empty,
            Description = result.Description,
            FinancialCode = result.FinancialCode,
            Warnings = result.Warnings,
            Message = result.Message,
            PayeeAccountNumber = result.PayeeAccountNumber,
            Result = result.Result
        };
    }
}