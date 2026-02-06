using Mediator.Ex.In.FinalizePromissory.Satna.Result.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.In.FinalizePromissory.Satna.Result.Models
{
    public class OutputRequest
    {
        public string RequestId { get; set; }

        public string SignedPdf { get; set; }

        public long PaymentId { get; set; }

        public string ClientInfo { get; set; }

        public string TransactionId { get; set; }


        internal static OutputRequest Set(InputRequest inputRequest, SatnaResult satnaResult)
        {
            if (inputRequest == null || satnaResult == null)
                return null;

            return new OutputRequest()
            {
                RequestId = inputRequest.RequestId,
                SignedPdf = inputRequest.SignedPdf,
                PaymentId = satnaResult.UserReferenceNumber.Substring(0, 10).ToSafeLong(),
                ClientInfo = inputRequest.ClientInfo,
                TransactionId = inputRequest.TransactionId
            };
        }
    }
}
