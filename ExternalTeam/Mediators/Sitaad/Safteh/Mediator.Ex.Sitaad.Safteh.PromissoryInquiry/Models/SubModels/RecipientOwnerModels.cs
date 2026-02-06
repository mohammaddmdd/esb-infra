using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.PromissoryInquiry.Models.SubModels;

public class RecipientOwnerInfo
{
    [JsonProperty("recipientType")]
    public string RecipientType { get; set; }

    [JsonProperty("recipientNN")]
    public string RecipientNN { get; set; }

    [JsonProperty("recipientCellphone")]
    public string RecipientCellphone { get; set; }

    [JsonProperty("recipientFullName")]
    public string RecipientFullName { get; set; }

    [JsonProperty("paymentPlace")]
    public string PaymentPlace { get; set; }

    [JsonProperty("description")]
    public string Description { get; set; }

    [JsonProperty("creationDate")]
    public string CreationDate { get; set; }

    [JsonProperty("creationTime")]
    public string CreationTime { get; set; }

    [JsonProperty("ownerNN")]
    public string OwnerNN { get; set; }

    [JsonProperty("ownerType")]
    public string OwnerType { get; set; }

    [JsonProperty("ownerFullName")]
    public string OwnerFullName { get; set; }

    [JsonProperty("ownerCellphone")]
    public string OwnerCellphone { get; set; }

    [JsonProperty("ownerAddress")]
    public string OwnerAddress { get; set; }

    [JsonProperty("ownerAccountNumber")]
    public string OwnerAccountNumber { get; set; }
}

public class RecipientOwnerInfoResult
{
    public string RecipientType { get; set; }

    public string RecipientNN { get; set; }

    public string RecipientCellphone { get; set; }

    public string RecipientFullName { get; set; }

    public string PaymentPlace { get; set; }

    public string Description { get; set; }

    public string CreationDate { get; set; }

    public string CreationTime { get; set; }

    public string OwnerNN { get; set; }

    public string OwnerType { get; set; }

    public string OwnerFullName { get; set; }

    public string OwnerCellphone { get; set; }

    public string OwnerAddress { get; set; }

    public string OwnerAccountNumber { get; set; }

    public static RecipientOwnerInfoResult Create(RecipientOwnerInfo ownerInfo)
    {
        if (ownerInfo == null) 
            return null;

        return new RecipientOwnerInfoResult
        {
            OwnerType = ownerInfo.OwnerType,
            OwnerNN = ownerInfo.OwnerNN,
            CreationDate = ownerInfo.CreationDate,
            CreationTime = ownerInfo.CreationTime,
            OwnerAddress = ownerInfo.OwnerAddress,
            Description = ownerInfo.Description,
            OwnerAccountNumber = ownerInfo.OwnerAccountNumber,
            OwnerCellphone = ownerInfo.OwnerCellphone,
            OwnerFullName = ownerInfo.OwnerFullName,
            PaymentPlace = ownerInfo.PaymentPlace,
            RecipientCellphone = ownerInfo.RecipientCellphone,
            RecipientFullName = ownerInfo.RecipientFullName,
            RecipientNN = ownerInfo.RecipientNN,
            RecipientType = ownerInfo.RecipientType
        };
    }
}