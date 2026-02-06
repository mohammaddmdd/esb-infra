namespace Mediator.Ex.Cbi.AcquirerInquiryIban.Calculator.Models
{
    public class InputRequest
    {
        public string ApplicantBicCode { get; set; }

        public string Iban { get; set; }

        public string OriginalKey { get; set; }

        public string SecurityTicket { get; set; }

        public string PaymentCode { get; set; }

        public string Reserve01 { get; set; }

        public string Reserve02 { get; set; }

        public string Reserve03 { get; set; }

        public string Amount { get; set; }        
    }
}
