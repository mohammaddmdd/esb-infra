using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.Ex.SaftehV3Hovita.PromissoryPublishFinalize.Models.SubModels
{
    public class FinalizePromissoryHovitaV3Transaction : TransactionObject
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

        public static FinalizePromissoryHovitaV3Transaction Set(InputRequest inputRequest, string encryptUnSignedPdf)
        {
            if (inputRequest is null) return null;

            return new FinalizePromissoryHovitaV3Transaction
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
