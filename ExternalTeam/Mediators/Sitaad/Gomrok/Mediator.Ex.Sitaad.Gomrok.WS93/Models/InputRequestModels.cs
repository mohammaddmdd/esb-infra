namespace Mediator.Ex.Sitaad.Gomrok.WS93.Models
{
    public class InputRequest
    {
        public string BankGuaranteeNo { get; set; }
        public string ExpirationDate { get; set; }
        public string PayeeAccountNumber { get; set; }
        public string GuarantorNationalNo { get; set; }
        public double GuaranteeAmount { get; set; }
    }
}
