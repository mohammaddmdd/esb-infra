using Newtonsoft.Json;

namespace Mediator.Ex.Hovita.Barat.EndorsementInquiry.Models;

public class OutputRequest
{
    [JsonProperty("ownerNN")]
    public string OwnerNationalNumber { get; set; }

    [JsonProperty("draftId")]
    public string DraftId { get; set; }

    [JsonProperty("endorsementSerialnumber")]
    public string EndorsementSerialNumber { get; set; }

    public static OutputRequest Create(InputRequest inputRequest)
    {
        if (inputRequest is null)
            return null;

        return new OutputRequest
        {
            DraftId = inputRequest.DraftId,
            EndorsementSerialNumber = inputRequest.EndorsementSerialNumber,
            OwnerNationalNumber = inputRequest.OwnerNationalNumber
        };
    }
}
