namespace Mediator.Ex.Hovita.Barat.PublishRequestInquiry.Models.SubModels
{
    public class ResultData
    {
        #region Properties
        public string RequestId { get; set; }

        public string PaymentId { get; set; }

        public string Tpn { get; set; }

        public string DueDate { get; set; }

        public long? Amount { get; set; }

        public string CreationDate { get; set; }

        public string CreationTime { get; set; }

        public string State { get; set; }

        public bool? Transferable { get; set; }

        public string IssuerType { get; set; }

        public bool? IssuerSanaCheck { get; set; }

        public string IssuerCellphone { get; set; }

        public string IssuerFullName { get; set; }

        public string IssuerAccountNumber { get; set; }

        public string IssuerNationalNumber { get; set; }

        public string IssuerAddress { get; set; }

        public string IssuerPostalCode { get; set; }

        public string IssuerDescription { get; set; }

        public string RecipientType { get; set; }

        public string RecipientNationalNumber { get; set; }

        public string RecipientCellphone { get; set; }

        public string RecipientFullName { get; set; }

        public string RecipientAddress { get; set; }

        public string RecipientAccountNumber { get; set; }

        public string RecipientPostalCode { get; set; }

        public string RecipientComment { get; set; }

        public string RecipientDescription { get; set; }

        public bool? RecipientSanaCheck { get; set; }

        public long? AcceptedAmount { get; set; }

        public string SepamCode { get; set; }

        public string PaymentPlace { get; set; }

        public string OwnerType { get; set; }

        public string OwnerNationalNumber { get; set; }

        public string OwnerCellphone { get; set; }

        public string OwnerFullName { get; set; }

        public string Pdf { get; set; }

        public string SerialNumber { get; set; }
        #endregion

        public static ResultData Create(Info info)
        {
            if (info is null)
                return null;

            return new ResultData
            {
                Pdf = info.Pdf,
                Tpn = info.Tpn,
                State = info.State,
                Amount = info.Amount,
                DueDate = info.DueDate,
                SepamCode = info.SepamCode,
                RequestId = info.RequestId,
                PaymentId = info.PaymentId,
                OwnerType = info.OwnerType,
                IssuerType = info.IssuerType,
                PaymentPlace = info.PaymentPlace,
                SerialNumber = info.SerialNumber,
                CreationDate = info.CreationDate,
                CreationTime = info.CreationTime,
                Transferable = info.Transferable,
                IssuerAddress = info.IssuerAddress,
                RecipientType = info.RecipientType,
                OwnerFullName = info.OwnerFullName,
                AcceptedAmount = info.AcceptedAmount,
                OwnerCellphone = info.OwnerCellphone,
                IssuerFullName = info.IssuerFullName,
                IssuerSanaCheck = info.IssuerSanaCheck,
                IssuerCellphone = info.IssuerCellphone,
                RecipientAddress = info.RecipientAddress,
                RecipientComment = info.RecipientComment,
                IssuerPostalCode = info.IssuerPostalCode,
                RecipientFullName = info.RecipientFullName,
                IssuerDescription = info.IssuerDescription,
                RecipientCellphone = info.RecipientCellphone,
                RecipientSanaCheck = info.RecipientSanaCheck,
                RecipientPostalCode = info.RecipientPostalCode,
                OwnerNationalNumber = info.OwnerNationalNumber,
                IssuerAccountNumber = info.IssuerAccountNumber,
                RecipientDescription = info.RecipientDescription,
                IssuerNationalNumber = info.IssuerNationalNumber,
                RecipientAccountNumber = info.RecipientAccountNumber,
                RecipientNationalNumber = info.RecipientNationalNumber,

            };
        }
    }
}
