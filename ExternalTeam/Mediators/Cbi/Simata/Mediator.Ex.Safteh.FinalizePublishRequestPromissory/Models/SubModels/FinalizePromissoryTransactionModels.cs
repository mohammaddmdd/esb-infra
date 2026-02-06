using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Safteh.FinalizePublishRequestPromissory.Models.SubModels
{
    [Serializable]
    public class FinalizePublishPromissoryTransaction : TransactionObject
    {
        #region SaftehInput

        public string SaftehRequestId { get; set; }

        public string SignedPdf { get; set; }

        public long? PaymentId { get; set; }

        public string ClientInfo { get; set; }

        #endregion

        public bool IsSuccess { get; set; }

        public string ErrorCode { get; set; }

        public string Message { get; set; }

        #region SaftehResult

        public string PromissoryId { get; set; }

        public string MultiSignedPdf { get; set; }

        #endregion      


        internal static FinalizePublishPromissoryTransaction Set(InputRequest saftehRequest)
        {
            if (saftehRequest == null)
                return null;

            return new FinalizePublishPromissoryTransaction
            {
                SaftehRequestId = saftehRequest.RequestId,
                SignedPdf = saftehRequest.SignedPdf,
                PaymentId = saftehRequest.PaymentId,
                ClientInfo = saftehRequest.ClientInfo              
            };
        }
    }
}
