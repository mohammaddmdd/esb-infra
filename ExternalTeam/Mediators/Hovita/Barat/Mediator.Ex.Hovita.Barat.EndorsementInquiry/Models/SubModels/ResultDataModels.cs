namespace Mediator.Ex.Hovita.Barat.EndorsementInquiry.Models.SubModels;

public class ResultData
{
    public string OwnerNN { get; set; }

    public string OwnerType { get; set; }

    public string OwnerCellphone { get; set; }

    public string OwnerAddress { get; set; }

    public string OwnerAccountNumber { get; set; }

    public string OwnerFullName { get; set; }

    public string RecipientType { get; set; }

    public string RecipientNN { get; set; }

    public string RecipientCellphone { get; set; }

    public string RecipientFullName { get; set; }

    public string RecipientShahabId { get; set; }

    public string RecipientBirthDate { get; set; }

    public string RecipientRegistrationDate { get; set; }

    public string RecipientBirthCityCode { get; set; }

    public string RecipientRegistrationCityCode { get; set; }

    public string RecipientPostalCode { get; set; }

    public string RecipientGender { get; set; }

    public string RecipientIdNumber { get; set; }

    public string PaymentPlace { get; set; }

    public string Description { get; set; }

    public string CreationDate { get; set; }

    public string CreationTime { get; set; }

    public string SerialNumber { get; set; }

    public string Amount { get; set; }

    public string CurrentAmount { get; set; }

    public static ResultData Create(Info response)
    {
        if (response is null)
            return null;

        return new ResultData
        {
            Amount = response.Amount,
            CreationDate = response.CreationDate,
            CreationTime = response.CreationTime,
            CurrentAmount = response.CurrentAmount,
            Description = response.Description,
            OwnerAccountNumber = response.OwnerAccountNumber,
            OwnerAddress = response.OwnerAddress,
            OwnerCellphone = response.OwnerCellphone,
            OwnerFullName = response.OwnerFullName,
            OwnerNN = response.OwnerNN,
            OwnerType = response.OwnerType,
            PaymentPlace = response.PaymentPlace,
            RecipientBirthCityCode = response.RecipientBirthCityCode,
            RecipientBirthDate = response.RecipientBirthDate,
            RecipientCellphone = response.RecipientCellphone,
            RecipientFullName = response.RecipientFullName,
            RecipientGender = response.RecipientGender,
            RecipientIdNumber = response.RecipientIdNumber,
            RecipientNN = response.RecipientNN,
            RecipientPostalCode = response.RecipientPostalCode,
            RecipientRegistrationCityCode = response.RecipientRegistrationCityCode,
            RecipientRegistrationDate = response.RecipientRegistrationDate,
            RecipientShahabId = response.RecipientShahabId,
            RecipientType = response.RecipientType,
            SerialNumber = response.SerialNumber
        };
    }
}
