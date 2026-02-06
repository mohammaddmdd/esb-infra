using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.Dgt.Pod.CorePlatform.RejectSettlement.Models.TransactionModels
{
    public class RejectSettlementTransaction :TransactionObject
    {

        #region InputRequest
        public string OriginalTransactionId { get; set; }

        public string SettlementId { get; set; }

        #endregion

        #region Response

        public string ReferenceNumber { get; set; }

        #endregion

        public string TransactionId { get; set; }

        public string ErrorCode { get; set; }

        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public DateTime? InsertDate { get; set; }

        public string TransactionType { get; set; }

        public string Message { get; set; }

        public string RequestZone { get; set; }



        public static RejectSettlementTransaction Create(InputRequest inputRequest, string type)
        {
            return new RejectSettlementTransaction
            {
                TransactionId = inputRequest.TransactionId,
                TransactionType = type,
                OriginalTransactionId = inputRequest.OriginalTransactionId ,
                SettlementId = inputRequest.SettlementId
            };
        }
    }
}
