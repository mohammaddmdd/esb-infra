namespace Mediator.Ex.Sitaad.Gomrok.WS99.Models
{
    public class InputRequest
    {
        public string BankGuaranteeNo { get; set; }

        public string ExpirationDate { get; set; }

        public string PayeeAccountNumber { get; set; }

        public string GoodsOwnerNationalNo { get; set; }

        public double TotalAmount { get; set; }

        public string UniqueSEPAMNumber { get; set; }

        public string IssuingBankGuaranteeSerialNumber { get; set; }
    }
}
