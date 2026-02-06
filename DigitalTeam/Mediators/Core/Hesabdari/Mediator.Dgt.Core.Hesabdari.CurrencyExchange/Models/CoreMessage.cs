namespace Mediator.Dgt.Core.Hesabdari.CurrencyExchange.Models
{
    public class CoreMessage
    {
        public string RsCode { get; set; }

        public string ErrorMessage { get; set; }


        public static CoreMessage Create(string rsCode, string errorMessage)
        {
            return new CoreMessage()
            {
                ErrorMessage = errorMessage,
                RsCode = rsCode

            };
        }
    }
}