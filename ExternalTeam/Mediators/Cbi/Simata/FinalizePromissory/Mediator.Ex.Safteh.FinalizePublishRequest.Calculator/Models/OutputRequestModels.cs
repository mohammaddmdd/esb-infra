using Mediator.Ex.Safteh.FinalizePublishRequest.Calculator.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Safteh.FinalizePublishRequest.Calculator.Models
{
    public class OutputRequest
    {
        public string RequestId { get; set; }
        public string SignedPdf { get; set; }
        public long PaymentId { get; set; }
        public string ClientInfo { get; set; }
        public string TransactionId { get; set; }
        public static OutputRequest Create(InputRequest inputRequest, BankSignResultData bankSignResult)
        {
            if (inputRequest == null || bankSignResult == null)
                return null;
            return new OutputRequest()
            {
                RequestId = inputRequest.RequestId,
                SignedPdf = bankSignResult.SignedData,
                ClientInfo = inputRequest.ClientInfo,
                PaymentId = inputRequest.PaymentId,
                TransactionId = inputRequest.TransactionId
            };
        }
    }

    public class Data
    {
        public string RequestId { get; set; }

        public string SignedPdf { get; set; }

        public long PaymentId { get; set; }

        public string ClientInfo { get; set; }

        public string TransactionId { get; set; }


        internal static OutputRequest Set(Test tst, Response response,long paymentId)
        {
            if (tst == null || response == null)
                return null;

            return new OutputRequest()
            {
                RequestId = tst.RequestId,
                SignedPdf = tst.SignedPdf,
                PaymentId = paymentId,
                ClientInfo = tst.ClientInfo,
                TransactionId = tst.TransactionId
            };
        }
    }
}