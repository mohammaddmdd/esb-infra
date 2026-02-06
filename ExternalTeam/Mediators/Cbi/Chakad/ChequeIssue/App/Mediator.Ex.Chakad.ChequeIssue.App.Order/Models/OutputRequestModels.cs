namespace Mediator.Ex.Chakad.ChequeIssue.App.Order.Models;

public class OutputRequest
{
    public string Signature { get; set; }

    public string TrackingCode { get; set; }

    public string IdCode { get; set; }

    public static OutputRequest Create(string trackingCode, string idCode, string signature)
    {
        return new OutputRequest
        {
            TrackingCode = trackingCode,
            Signature = signature,
            IdCode = idCode
        };
    }
}
