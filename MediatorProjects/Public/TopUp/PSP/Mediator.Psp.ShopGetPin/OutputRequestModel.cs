using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.Psp.ShopGetPin
{
    public class OutputRequestModel
    {
        public string invoiceId { get; set; }
        public int pinCount { get; set; }
        public string productCode { get; set; }
        public string amount { get; set; }
        public string cardNumber { get; set; }
        public string referenceNumber { get; set; }
        public string traceNumber { get; set; }
        public string transactionDate { get; set; }
        public string username { get; set; }
        public MerchantOutputRequest merchant { get; set; }
        public string otherParams { get; set; }

        internal static OutputRequestModel Set(InputRequestModel inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequestModel
            {
                invoiceId = inputRequest.InvoiceId,
                pinCount = inputRequest.PinCount,
                productCode = inputRequest.ProductCode,
                username = SystemSettings.RequestManagerOptions.MediatorOptions["ShopUsername"],
                amount = inputRequest.Amount,
                cardNumber = inputRequest.CardNumber,
                referenceNumber = inputRequest.ReferenceNumber,
                traceNumber = inputRequest.TraceNumber,
                transactionDate = inputRequest.TransactionDate,
                merchant = MerchantOutputRequest.Set(inputRequest.Merchant),
                otherParams = inputRequest?.OtherParams == null ? string.Empty : OtherParamsOutputRequest.Set(inputRequest.OtherParams).ToJson()
            };
        }
    }
    public class MerchantOutputRequest
    {
        public string merchantCode { get; set; }
        public string categoryCode { get; set; }
        public string terminalType { get; set; }
        public string terminalTypeName { get; set; }
        public string terminalCode { get; set; }
        public string ip { get; set; }

        internal static MerchantOutputRequest Set(MerchantInputRequest merchantInputRequest)
        {
            if (merchantInputRequest == null)
                return null;

            return new MerchantOutputRequest
            {
                merchantCode = merchantInputRequest.MerchantCode,
                categoryCode = !string.IsNullOrWhiteSpace(merchantInputRequest.CategoryCode) ? merchantInputRequest.CategoryCode : "1111",
                terminalType = merchantInputRequest.TerminalType,
                terminalTypeName = merchantInputRequest.TerminalTypeName ?? string.Empty,
                terminalCode = merchantInputRequest.TerminalCode,
                ip = !string.IsNullOrWhiteSpace(merchantInputRequest.Ip) ? merchantInputRequest.Ip : "127.0.0.1"
            };
        }
    }

    public class OtherParamsOutputRequest
    {
        public string nationalCode { get; set; }

        internal static OtherParamsOutputRequest Set(OtherParamsInputRequest otherParamsInputRequest)
        {
            if (otherParamsInputRequest == null)
                return null;
            return new OtherParamsOutputRequest
            {
                nationalCode = otherParamsInputRequest.NationalCode
            };
        }
    }
}
