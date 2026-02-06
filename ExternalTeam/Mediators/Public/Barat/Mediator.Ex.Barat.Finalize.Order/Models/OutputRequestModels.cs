namespace Mediator.Ex.Barat.Finalize.Order.Models;

public class OutputRequest
{
    public string RequestId { get; set; }
    public string SignedPdf { get; set; }
    public string ClientInfo { get; set; }

    public static OutputRequest Create(InputRequest inputRequest, string signedPdf)
    {
        if (inputRequest is null || string.IsNullOrWhiteSpace(signedPdf))
            return null;

        return new OutputRequest
        { 
            RequestId = inputRequest.RequestId,
            SignedPdf = signedPdf,
            ClientInfo = inputRequest.ClientInfo
        };
    }
}