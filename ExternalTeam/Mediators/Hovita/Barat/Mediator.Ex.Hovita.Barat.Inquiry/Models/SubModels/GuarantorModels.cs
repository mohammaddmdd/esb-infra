using Newtonsoft.Json;

namespace Mediator.Ex.Hovita.Barat.Inquiry.Models.SubModels;

public class GuarantorResponse
{
    [JsonProperty("guaranteeType")]
    public string GuaranteeType { get; set; }

    [JsonProperty("guaranteeNN")]
    public string GuaranteeNN { get; set; }

    [JsonProperty("guaranteeCellphone")]
    public string GuaranteeCellphone { get; set; }

    [JsonProperty("guaranteeAccountNumber")]
    public string GuaranteeAccountNumber { get; set; }

    [JsonProperty("guaranteeFullName")]
    public string GuaranteeFullName { get; set; }

    [JsonProperty("guaranteeAdress")]
    public string GuaranteeAdress { get; set; }

    [JsonProperty("description")]
    public string Description { get; set; }

    [JsonProperty("paymentPlace")]
    public string PaymentPlace { get; set; }

    [JsonProperty("creationDate")]
    public string CreationDate { get; set; }

    [JsonProperty("creationTime")]
    public string CreationTime { get; set; }

}
public class GuarantorResult
{
    public string GuaranteeType { get; set; }

    public string GuaranteeNN { get; set; }

    public string GuaranteeCellphone { get; set; }

    public string GuaranteeAccountNumber { get; set; }

    public string GuaranteeFullName { get; set; }

    public string GuaranteeAdress { get; set; }

    public string Description { get; set; }

    public string PaymentPlace { get; set; }

    public string CreationDate { get; set; }

    public string CreationTime { get; set; }

    public static GuarantorResult Create(GuarantorResponse response)
    {
        if (response is null) return null;

        return new GuarantorResult
        {
            CreationDate = response.CreationDate,
            CreationTime = response.CreationTime,
            Description = response.Description,
            GuaranteeAccountNumber = response.GuaranteeAccountNumber,
            GuaranteeAdress = response.GuaranteeAdress,
            GuaranteeCellphone = response.GuaranteeCellphone,
            GuaranteeFullName = response.GuaranteeFullName,
            GuaranteeNN = response.GuaranteeNN,
            GuaranteeType = response.GuaranteeType,
            PaymentPlace = response.PaymentPlace
        };
    }
}
