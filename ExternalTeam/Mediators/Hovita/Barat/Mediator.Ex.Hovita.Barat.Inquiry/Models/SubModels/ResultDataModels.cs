namespace Mediator.Ex.Hovita.Barat.Inquiry.Models.SubModels;

public class ResultData
{
    public string IssuerType { get; set; }
    public string IssuerNN { get; set; }

    public string IssuerCellphone { get; set; }

    public string IssuerFullName { get; set; }

    public string IssuerAccountNumber { get; set; }

    public string IssuerAddress { get; set; }

    public string IssuerPostalCode { get; set; }

    public string RecipientType { get; set; }

    public string RecipientNN { get; set; }

    public string RecipientCellphone { get; set; }

    public string RecipientFullName { get; set; }

    public string RecipientPostalCode { get; set; }

    public string RecipientAccountNumber { get; set; }

    public string PaymentPlace { get; set; }

    public long? Amount { get; set; }

    public string DueDate { get; set; }

    public string Description { get; set; }

    public string CreationDate { get; set; }

    public string CreationTime { get; set; }

    public string State { get; set; }

    public string PaymentId { get; set; }

    public string Tpn { get; set; }

    public bool? Transferable { get; set; }

    public string IssuerClientName { get; set; }

    public string IssuerEnClientName { get; set; }

    public string RecipientClientName { get; set; }

    public string RecipientEnClientName { get; set; }

    public string SepamCode { get; set; }

    public string OwnerType { get; set; }

    public string OwnerNN { get; set; }

    public string OwnerCellphone { get; set; }

    public string OwnerFullName { get; set; }

    public long? RemainingAmount { get; set; }

    public List<GuarantorResult> Guarantors { get; set; }

    public List<EndorsementResult> Endorsements { get; set; }

    public List<SettlementResult> Settlements { get; set; }

    public bool? IsEndorsed { get; set; }

    public bool? IsGuaranteed { get; set; }

    public static ResultData Create(Info info)
    {
        if (info is null)
            return null;

        return new ResultData
        {
            IssuerNN = info.IssuerNN,
            IssuerType = info.IssuerType,
            IssuerCellphone = info.IssuerCellphone,
            IssuerFullName = info.IssuerFullName,
            IssuerAccountNumber = info.IssuerAccountNumber,
            IssuerAddress = info.IssuerAddress,
            IssuerPostalCode = info.IssuerPostalCode,
            RecipientType = info.RecipientType,
            RecipientNN = info.RecipientNN,
            RecipientCellphone = info.RecipientCellphone,
            RecipientFullName = info.RecipientFullName,
            RecipientPostalCode = info.RecipientPostalCode,
            RecipientAccountNumber = info.RecipientAccountNumber,
            PaymentPlace = info.PaymentPlace,
            Amount = info.Amount,
            DueDate = info.DueDate,
            Description = info.Description,
            CreationDate = info.CreationDate,
            CreationTime = info.CreationTime,
            Endorsements = info.Endorsements?.Select(EndorsementResult.Create).ToList(),
            Guarantors = info.Guarantors?.Select(GuarantorResult.Create).ToList(),
            IsEndorsed = info.IsEndorsed,
            IsGuaranteed = info.IsGuaranteed,
            IssuerClientName = info.IssuerClientName,
            IssuerEnClientName = info.IssuerEnClientName,
            RecipientClientName = info.RecipientClientName,
            RecipientEnClientName = info.RecipientEnClientName,
            OwnerCellphone = info.OwnerCellphone,
            OwnerFullName = info.OwnerFullName,
            OwnerNN = info.OwnerNN,
            OwnerType = info.OwnerType,
            SepamCode = info.SepamCode,
            PaymentId = info.PaymentId,
            Tpn = info.Tpn,
            Transferable = info.Transferable,
            RemainingAmount = info.RemainingAmount,
            Settlements = info.Settlements?.Select(SettlementResult.Create).ToList(),
            State = info.State
        };
    }
}
