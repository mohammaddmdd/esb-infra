using Newtonsoft.Json;

namespace Mediator.Ex.Hovita.Barat.RoleInquiry.Models;

public class OutputRequest
{
    [JsonProperty("nationalNumber")]
    public string NationalNumber { get; set; }

    [JsonProperty("draftId")]
    public string DraftId { get; set; }    

    public static OutputRequest Create(InputRequest inputRequest)
    {
        if (inputRequest is null)
            return null;

        return new OutputRequest
        {
            NationalNumber = inputRequest.NationalNumber,
            DraftId = inputRequest.DraftId,              
        };
    }
}
