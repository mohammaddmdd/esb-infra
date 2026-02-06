

namespace Mediator.Ex.In.InquiryIbanCbi.Order
{
    public class OutputRequestModel
    {
        public string Iban { get; set; }
        public string PaymentCode { get; set; }

        internal static OutputRequestModel Set(RequestModel requestModel)
        {
            return new OutputRequestModel()
            {
                Iban = requestModel.Iban,
                PaymentCode = requestModel.PaymentCode
            };
        }
    }
}
