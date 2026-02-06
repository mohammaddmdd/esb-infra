namespace Mediator.Ex.Dgt.Ahkam.AccountInquiry.Order.Models
{
    public class OutputRequest
    {
        public string Iban { get; set; }      

        internal static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;
            return new OutputRequest { Iban = inputRequest.AccountNumber };
        }
    }
}
