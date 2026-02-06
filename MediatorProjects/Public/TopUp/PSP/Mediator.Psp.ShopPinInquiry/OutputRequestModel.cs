using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.Psp.ShopPinInquiry
{
    public class OutputRequestModel
    {
        public string invoiceId { get; set; }
        public string productCode { get; set; }
        public string username { get; set; }

        internal static OutputRequestModel Set(InputRequestModel internalRequestModel)
        {
            if (internalRequestModel == null)
                return null;

            return new OutputRequestModel
            {
                invoiceId = internalRequestModel.InvoiceId,
                productCode = internalRequestModel.ProductCode,
                username = SystemSettings.RequestManagerOptions.MediatorOptions["ShopUsername"]
            };
        }
    }
}
