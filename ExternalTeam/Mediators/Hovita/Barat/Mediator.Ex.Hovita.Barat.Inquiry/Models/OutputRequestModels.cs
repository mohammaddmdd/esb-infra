using Newtonsoft.Json;

namespace Mediator.Ex.Hovita.Barat.Inquiry.Models;

public class OutputRequest
{
    [JsonProperty("issuerNN")]
    public string IssuerNN { get; set; }

    [JsonProperty("draftId")]
    public string DraftId { get; set; }    

    public static OutputRequest Create(InputRequest inputRequest)
    {
        if (inputRequest is null)
            return null;

        return new OutputRequest
        {
            IssuerNN = inputRequest.IssuerNN,
            DraftId = inputRequest.DraftId,              
        };
    }
}
