using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;

namespace Mediator.Ex.Safteh.RequestFinalize.Models.SubModels
{
    [Serializable]
    public class FinalizePromissoryV3Transaction : TransactionObject
    {
        #region SaftehInput

        public string SaftehRequestId { get; set; }

        public string SignedIssuePdf { get; set; }

        public long? PaymentId { get; set; }

        public string ClientInfo { get; set; }

        #endregion

        public bool IsSuccess { get; set; }

        public string ErrorCode { get; set; }

        public string Message { get; set; }

        #region SaftehResult
        
        public string MultiSignedIssuePdf { get; set; }

        public string PromissoryId { get; set; }
        #endregion

        internal static FinalizePromissoryV3Transaction Set(InputRequest saftehRequest)
        {
            if (saftehRequest is null)  return null;

            return new FinalizePromissoryV3Transaction
            {
                SaftehRequestId = saftehRequest.RequestId,
                SignedIssuePdf = saftehRequest.SignedIssuePdf,
                PaymentId = saftehRequest.PaymentId,
                ClientInfo = saftehRequest.ClientInfo
            };
        }
    }
}
