using System.Collections.Generic;

namespace Mediator.In.Core.TransferOrInnerBankCashingForElectronicCheque.Models
{
    public class TransferSayadChequeInputRequestModel
    {
        public string SayadId { get; set; }
        public string ChequeNumber { get; set; }
        public string Amount { get; set; }
        public string ChequeDate { get; set; }
        public string ChequeType { get; set; }
        public string ChequeMedia { get; set; }
        public string AcquireIban { get; set; }
        public string AcquireDepositNumber { get; set; }
        public string AcquireTransferMoney { get; set; }
        public string CarrierNationalCode { get; set; }
        public string CarrierNationality { get; set; }
        public string CarrierLastName { get; set; }
        public string CarrierName { get; set; }
        public string RearImage { get; set; }
        public string FrontImage { get; set; }
        public List<Acquire> Acquires { get; set; }
        public string AcquireBranchCode { get; set; }
        public bool CanBouncedCheque { get; set; }
        public bool IsChequeSigned { get; set; }
    }
}