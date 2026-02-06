namespace Mediator.Dgt.Core.AsnadEtebariRiali.InquiryCustomerCredit.Models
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