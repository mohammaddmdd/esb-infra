using Newtonsoft.Json;

namespace Mediator.Ex.Hovita.Barat.Inquiry.Models.SubModels;

public class EndorsementResponse
{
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

    [JsonProperty("recipientType")]
    public string RecipientType { get; set; }

    [JsonProperty("recipientNN")]
    public string RecipientNN { get; set; }

    [JsonProperty("recipientCellphone")]
    public string RecipientCellphone { get; set; }

    [JsonProperty("recipientFullName")]
    public string RecipientFullName { get; set; }

    [JsonProperty("serialNumber")]
    public string SerialNumber { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("currentAmount")]
    public long? CurrentAmount { get; set; }

    [JsonProperty("sepamTransferCode")]
    public string SepamTransferCode { get; set; }

    [JsonProperty("sepamTransferType")]
    public string SepamTransferType { get; set; }

    [JsonProperty("creationDate")]
    public string CreationDate { get; set; }

    [JsonProperty("creationTime")]
    public string CreationTime { get; set; }

    [JsonProperty("paymentPlace")]
    public string PaymentPlace { get; set; }

    [JsonProperty("description")]
    public string Description { get; set; }
}
public class EndorsementResult
{
    public string OwnerNN { get; set; }

    public string OwnerType { get; set; }

    public string OwnerFullName { get; set; }

    public string OwnerCellphone { get; set; }

    public string OwnerAddress { get; set; }

    public string OwnerAccountNumber { get; set; }

    public string RecipientType { get; set; }

    public string RecipientNN { get; set; }

    public string RecipientCellphone { get; set; }

    public string RecipientFullName { get; set; }

    public string SerialNumber { get; set; }

    public long? Amount { get; set; }

    public long? CurrentAmount { get; set; }

    public string SepamTransferCode { get; set; }

    public string SepamTransferType { get; set; }

    public string CreationDate { get; set; }

    public string CreationTime { get; set; }

    public string PaymentPlace { get; set; }

    public string Description { get; set; }

    public static EndorsementResult Create(EndorsementResponse response)
    {
        if(response is null)
            return null;
        return new EndorsementResult
        {
            Amount = response.Amount,
            CurrentAmount = response.CurrentAmount,
            CreationDate = response.CreationDate,
            CreationTime = response.CreationTime,
            Description = response.Description,
            OwnerAccountNumber = response.OwnerAccountNumber,
            OwnerAddress = response.OwnerAddress,
            OwnerCellphone = response.OwnerCellphone,
            OwnerFullName = response.OwnerFullName,
            OwnerNN = response.OwnerNN,
            OwnerType = response.OwnerType,
            PaymentPlace = response.PaymentPlace,
            RecipientCellphone = response.RecipientCellphone,
            RecipientFullName = response.RecipientFullName,
            RecipientNN = response.RecipientNN,
            RecipientType = response.RecipientType,
            SepamTransferCode = response.SepamTransferCode,
            SepamTransferType = response.SepamTransferType,
            SerialNumber = response.SerialNumber
        };
    }
}
