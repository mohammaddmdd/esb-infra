namespace Mediator.Proxy.Gomrok.WS94.Models.SubModels;

public class NixResultData
{
    public string TraceId { get; set; }

    public bool? Result { get; set; }

    public string Description { get; set; }

    public string PayeeAccountNumber { get; set; }

    public string FinancialCode { get; set; }

    public string Warnings { get; set; }

    public string Message { get; set; }
}
public class SitadResultData
{
    public string TraceId { get; set; } = string.Empty;

    public bool? Result { get; set; }

    public string Description { get; set; }

    public string PayeeAccountNumber { get; set; }

    public string FinancialCode { get; set; }

    public string Warnings { get; set; }

    public string Message { get; set; }
}
