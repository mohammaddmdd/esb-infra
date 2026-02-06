using System.Collections.Generic;

namespace Mediator.In.Core.TransferOrInnerBankCashingForElectronicCheque.Models
{
    public class InnerBankCashingForElectronicChequeInputRequestModel
    {
        public string SayadId { get; set; }
        public string SerialNo { get; set; }
        public string FromIban { get; set; }
        public string CashingAmount { get; set; }
        public string CashingDueDate { get; set; }
        public int ChequeType { get; set; }
        public int ChequeMedia { get; set; }
        public List<string> HolderShahabId { get; set; }
        public List<string> HolderIdCode { get; set; }
        public List<int> HolderIdentifierType { get; set; }
        public string HolderDepositNumber { get; set; }
        public int BounceCheque { get; set; }
        public string CarrierShahabId { get; set; }
        public string CarrierIdCode { get; set; }
        public int? CarrierIdentifierType { get; set; }
    }
}