namespace Mediator.Ex.TaxPayer.AccountBalanceRequest.Models
{
    public class OutputRequest
    {
        public string NationalCode { get; set; }

        public string Iban { get; set; }

        public static OutputRequest Set(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                NationalCode = inputRequest.CustomerId,
                Iban = inputRequest.Iban
            };
        }
    }
}
