

using System.ComponentModel;

namespace Mediator.CentralBankServices.InquiryIbanV1.Order.Models
{
    public class OutputRequest
    {
        public string Iban { get; set; }
        public string PaymentId { get; set; }

        public static OutputRequest Create(string iban, string paymentCode)
        {
            if (string.IsNullOrWhiteSpace(iban))
                return null;

            return new OutputRequest
            {
                Iban = iban,
                PaymentId = paymentCode
            };
        }

    }

    public class PodOutputRequest
    {
        public string Sheba { get; set; }
        public static PodOutputRequest CreatePodRequest(string iban)
        {
            if (string.IsNullOrWhiteSpace(iban))
                return null;

            return new PodOutputRequest
            {
                Sheba = iban
            };

        }
    }
}
