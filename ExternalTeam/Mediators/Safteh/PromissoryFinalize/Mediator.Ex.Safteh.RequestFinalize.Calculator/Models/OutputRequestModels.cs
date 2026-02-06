using Mediator.Ex.Safteh.RequestFinalize.Calculator.Models.SubModels;

namespace Mediator.Ex.Safteh.RequestFinalize.Calculator.Models
{
    public class OutputRequest
    {
        public string RequestId { get; set; }

        public string SignedIssuePdf { get; set; }

        public long? PaymentId { get; set; }

        public string ClientInfo { get; set; }

        public string TransactionId { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, BankSignResultData bankSignResult)
        {
            if (inputRequest is null || bankSignResult is null)
                return null;

            return new OutputRequest()
            {
                RequestId = inputRequest.RequestId,
                SignedIssuePdf = bankSignResult.SignedData,
                ClientInfo = inputRequest.ClientInfo,
                PaymentId = inputRequest.PaymentId,
                TransactionId = inputRequest.TransactionId
            };
        }
    }
}
