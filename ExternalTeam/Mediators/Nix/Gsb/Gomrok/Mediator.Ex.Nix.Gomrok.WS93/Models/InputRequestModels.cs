namespace Mediator.Ex.Nix.Gomrok.WS93.Models
{
    public class InputRequest
    {                                
        public string PayeeAccountNumber { get; set; }

        public string BankGuaranteeNo { get; set; }

        public double? GuaranteeAmount { get; set; }

        public string GuarantorNationalNo { get; set; }

        public string ExpirationDate { get; set; }
    }
}
