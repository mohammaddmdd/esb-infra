namespace Mediator.Ex.In.InquiryIbanReceiveCbi.Models
{
    public class OutputRequest
    {
        public string Iban { get; set; }
        public string PaymentCode { get; set; }

        public static OutputRequest Set(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;
            return new OutputRequest()
            {
                Iban = inputRequest.Iban,
                PaymentCode = inputRequest.PaymentCode
            };
        }
    }
}
