

using Newtonsoft.Json;

namespace Mediator.Ex.Hovita.Barat.MyDraftInquiry.Models.SubModels
{
    public class DraftResponse
    {
        #region ResponseProp
        [JsonProperty("role")]
        public string Role { get; set; }

        [JsonProperty("draftId")]
        public string DraftId { get; set; }

        [JsonProperty("issuerType")]
        public string IssuerType { get; set; }

        [JsonProperty("issuerNN")]
        public string IssuerNN { get; set; }

        [JsonProperty("issuerCellphone")]
        public string IssuerCellphone { get; set; }

        [JsonProperty("issuerFullName")]
        public string IssuerFullName { get; set; }

        [JsonProperty("issuerAccountNumber")]
        public string IssuerAccountNumber { get; set; }

        [JsonProperty("issuerAddress")]
        public string IssuerAddress { get; set; }

        [JsonProperty("recipientType")]
        public string RecipientType { get; set; }

        [JsonProperty("recipientNN")]
        public string RecipientNN { get; set; }

        [JsonProperty("recipientCellphone")]
        public string RecipientCellphone { get; set; }

        [JsonProperty("recipientFullName")]
        public string RecipientFullName { get; set; }

        [JsonProperty("recipientAddress")]
        public string RecipientAddress { get; set; }

        [JsonProperty("ownerType")]
        public string OwnerType { get; set; }

        [JsonProperty("ownerNN")]
        public string OwnerNN { get; set; }

        [JsonProperty("ownerCellphone")]
        public string OwnerCellphone { get; set; }

        [JsonProperty("ownerFullName")]
        public string OwnerFullName { get; set; }

        [JsonProperty("paymentPlace")]
        public string PaymentPlace { get; set; }

        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        [JsonProperty("remainingAmount")]
        public decimal? RemainingAmount { get; set; }

        [JsonProperty("dueDate")]
        public string DueDate { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("paymentId")]
        public long? PaymentId { get; set; }

        [JsonProperty("creationDate")]
        public string CreationDate { get; set; }

        [JsonProperty("creationTime")]
        public string CreationTime { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("transferable")]
        public bool? Transferable { get; set; }

        [JsonProperty("issuerClientName")]
        public string IssuerClientName { get; set; }

        [JsonProperty("issuerEnClientName")]
        public string IssuerEnClientName { get; set; }

        [JsonProperty("recipientClientName")]
        public string RecipientClientName { get; set; }

        [JsonProperty("recipientEnClientName")]
        public string RecipientEnClientName { get; set; }

        [JsonProperty("sepamCode")]
        public string SepamCode { get; set; }

        [JsonProperty("isEndorsed")]
        public bool? IsEndorsed { get; set; }

        [JsonProperty("isGuaranteed")]
        public bool? IsGuaranteed { get; set; }
        #endregion
    }

    public class DraftResult
    {

        public string Role { get; set; }

        public string DraftId { get; set; }

        public string IssuerType { get; set; }

        public string IssuerNN { get; set; }

        public string IssuerCellphone { get; set; }

        public string IssuerFullName { get; set; }

        public string IssuerAccountNumber { get; set; }

        public string IssuerAddress { get; set; }

        public string RecipientType { get; set; }

        public string RecipientNN { get; set; }

        public string RecipientCellphone { get; set; }

        public string RecipientFullName { get; set; }

        public string RecipientAddress { get; set; }

        public string OwnerType { get; set; }

        public string OwnerNN { get; set; }

        public string OwnerCellphone { get; set; }

        public string OwnerFullName { get; set; }

        public string PaymentPlace { get; set; }

        public decimal? Amount { get; set; }

        public decimal? RemainingAmount { get; set; }

        public string DueDate { get; set; }

        public string Description { get; set; }

        public long? PaymentId { get; set; }

        public string CreationDate { get; set; }

        public string CreationTime { get; set; }

        public string State { get; set; }

        public bool? Transferable { get; set; }

        public string IssuerClientName { get; set; }

        public string IssuerEnClientName { get; set; }

        public string RecipientClientName { get; set; }

        public string RecipientEnClientName { get; set; }

        public string SepamCode { get; set; }

        public bool? IsEndorsed { get; set; }

        public bool? IsGuaranteed { get; set; }

        public static DraftResult Create(DraftResponse res)
        {
            if (res == null)
                return null;

            return new DraftResult
            {
                Role = res.Role,
                DraftId = res.DraftId,

                IssuerType = res.IssuerType,
                IssuerNN = res.IssuerNN,
                IssuerCellphone = res.IssuerCellphone,
                IssuerFullName = res.IssuerFullName,
                IssuerAccountNumber = res.IssuerAccountNumber,
                IssuerAddress = res.IssuerAddress,

                RecipientType = res.RecipientType,
                RecipientNN = res.RecipientNN,
                RecipientCellphone = res.RecipientCellphone,
                RecipientFullName = res.RecipientFullName,
                RecipientAddress = res.RecipientAddress,

                OwnerType = res.OwnerType,
                OwnerNN = res.OwnerNN,
                OwnerCellphone = res.OwnerCellphone,
                OwnerFullName = res.OwnerFullName,

                PaymentPlace = res.PaymentPlace,
                Amount = res.Amount,
                RemainingAmount = res.RemainingAmount,

                DueDate = res.DueDate,
                Description = res.Description,
                PaymentId = res.PaymentId,

                CreationDate = res.CreationDate,
                CreationTime = res.CreationTime,
                State = res.State,

                Transferable = res.Transferable,

                IssuerClientName = res.IssuerClientName,
                IssuerEnClientName = res.IssuerEnClientName,
                RecipientClientName = res.RecipientClientName,
                RecipientEnClientName = res.RecipientEnClientName,

                SepamCode = res.SepamCode,
                IsEndorsed = res.IsEndorsed,
                IsGuaranteed = res.IsGuaranteed
            };
        }

    }
}
