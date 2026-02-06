using Mediator.Ex.Sitaad.Safteh.PromissoryPublishFinalize.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.Ex.SaftehV3Hovita.PromissoryPublishFinalize.Models.SubModels
{
    public class FinalizePromissoryTransaction : TransactionObject
    {

        #region SaftehInput

        public string SaftehRequestId { get; set; }

        public string SignedPdf { get; set; }

        public string UnSignedPdf { get; set; }

        public long? PaymentId { get; set; }

        public string ClientInfo { get; set; }

        #endregion

        public bool IsSuccess { get; set; }

        public string ErrorCode { get; set; }

        public string Message { get; set; }

        #region SaftehResult

        public string MultiSignedPdf { get; set; }

        public string PromissoryId { get; set; }

        #endregion

        public static FinalizePromissoryTransaction Set(InputRequest inputRequest, string encryptUnSignedPdf)
        {
            if (inputRequest is null) return null;

            return new FinalizePromissoryTransaction
            {
                ClientInfo = inputRequest.ClientInfo,
                SignedPdf = inputRequest.SignedPdf,
                SaftehRequestId = inputRequest.RequestId,
                PaymentId = inputRequest.PaymentId,
                UnSignedPdf = encryptUnSignedPdf
            };
        }
    }
}
