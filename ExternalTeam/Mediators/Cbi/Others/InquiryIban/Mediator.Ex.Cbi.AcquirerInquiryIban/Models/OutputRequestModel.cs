
namespace Mediator.Ex.Cbi.AcquirerInquiryIban.Models
{
    public class OutputRequest
    {
        public string ApplicantBicCode { get; set; }

        public string Iban { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, bool isGovernmentIban)
        {
            return isGovernmentIban
                ? OutputRequestGovernment.Create(inputRequest)
                : OutputRequestNormal.Create(inputRequest);
        }
    }

    public class OutputRequestNormal : OutputRequest
    {
        public string OriginalKey { get; set; }

        public string SecurityTicket { get; set; }

        public string PaymentCode { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            return new OutputRequestNormal()
            {
                ApplicantBicCode = inputRequest.ApplicantBicCode,
                Iban = inputRequest.Iban,
                OriginalKey = inputRequest.OriginalKey,
                SecurityTicket = inputRequest.SecurityTicket,
                PaymentCode = inputRequest.PaymentCode
            };
        }
    }

    public class OutputRequestGovernment : OutputRequest
    {
        public string PaymentID { get; set; }

        public string Amount { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            return new OutputRequestGovernment()
            {
                ApplicantBicCode = inputRequest.ApplicantBicCode,
                Iban = inputRequest.Iban,
                PaymentID = inputRequest.PaymentCode,
                Amount = inputRequest.Amount
            };
        }
    }
}
