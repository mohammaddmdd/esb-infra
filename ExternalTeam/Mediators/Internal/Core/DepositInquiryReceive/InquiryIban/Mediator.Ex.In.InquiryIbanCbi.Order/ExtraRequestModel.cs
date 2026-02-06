

namespace Mediator.Ex.In.InquiryIbanCbi.Order
{
    public class ExtraRequestModel
    {
        public string ReferenceNumber { get; set; }
        public string PaymentCode { get; set; }
        public string RequestedIban { get; set; }

        internal static ExtraRequestModel Set(RequestModel requestModel)
        {
            return new ExtraRequestModel()
            {
                ReferenceNumber = requestModel.ReferenceNumber ?? string.Empty,
                PaymentCode = requestModel.PaymentCode ?? string.Empty,
                RequestedIban = requestModel.Iban ?? string.Empty
            };
        }
    }
}
