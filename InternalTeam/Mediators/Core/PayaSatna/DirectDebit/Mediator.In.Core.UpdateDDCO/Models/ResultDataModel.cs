namespace Mediator.In.Core.UpdateDDCO.Models
{
    public class ResultDataModel
    {
        public string EndToEndId { get; set; }
        public string CreditorName { get; set; }
        public string CreditorBank { get; set; }
        public string CreditorId { get; set; }
        public string CreditorIban { get; set; }
        public string CreditorBranchId { get; set; }
        public string DebtorBank { get; set; }
        public string DebtorName { get; set; }
        public string DebtorId { get; set; }
        public string DebtorIban { get; set; }
        public string DebtorBranchId { get; set; }
        public string Amount { get; set; }
        public string RequestCollectionDate { get; set; }
        public string TransferMoneyBillNumber { get; set; }
        public string Currency { get; set; }
        public string PreNotificationDate { get; set; }
        public string PreNotificationId { get; set; }
        public string PurposeCode { get; set; }
        public string ReferredDocNumber { get; set; }
        public string AdditionalInformation { get; set; }
        public string State { get; set; }
        public string MandateRequestId { get; set; }
        public string MaxAmount { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }

        public static ResultDataModel Set(ResponseModel response)
        {
            if (response == null)
                return null;

            return new ResultDataModel
            {
                EndToEndId = response.EndToEndId,
                CreditorName = response.CreditorName,
                CreditorBank = response.CreditorBank,
                CreditorId = response.CreditorId,
                CreditorIban = response.CreditorIban,
                CreditorBranchId = response.CreditorBranchId,
                DebtorBank = response.DebtorBank,
                DebtorName = response.DebtorName,
                DebtorId = response.DebtorId,
                DebtorIban = response.DebtorIban,
                DebtorBranchId = response.DebtorBranchId,
                Amount = response.Amount,
                RequestCollectionDate = response.RequestCollectionDate,
                TransferMoneyBillNumber = response.TransferMoneyBillNumber,
                Currency = response.Currency,
                PreNotificationDate = response.PreNotificationDate,
                PreNotificationId = response.PreNotificationId,
                PurposeCode = response.PurposeCode,
                ReferredDocNumber = response.ReferredDocNumber,
                AdditionalInformation = response.AdditionalInformation,
                State = response.State,
                MandateRequestId = response.MandateRequestId,
                MaxAmount = response.MaxAmount,
                FromDate = response.FromDate,
                ToDate = response.ToDate
            };
        }

    }

}


