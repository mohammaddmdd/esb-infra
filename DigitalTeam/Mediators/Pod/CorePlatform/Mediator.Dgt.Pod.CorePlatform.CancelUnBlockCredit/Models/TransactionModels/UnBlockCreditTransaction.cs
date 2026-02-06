using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.Dgt.Pod.CorePlatform.CancelUnBlockCredit.Models.TransactionModels
{
    public class UnBlockCreditTransaction : TransactionObject
    {
        #region InputRequest
        public string HashCode { get; set; }

        public decimal? Amount { get; set; }

        public string BlockType { get; set; }

        #endregion

        #region Response

        public string ReferenceNumber { get; set; }

        #endregion

        public string TransactionId { get; set; }

        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public DateTime? InsertDate { get; set; }

        public string ErrorCode { get; set; }

        public string TransactionType { get; set; }

        public string Message { get; set; }

        public string RequestZone { get; set; }

        public static UnBlockCreditTransaction Create(InputRequest inputRequest, string type)
        {
            if (inputRequest == null)
            {
                return null;
            }

            return new UnBlockCreditTransaction
            {
                TransactionId = inputRequest.TransactionId,
                Amount = inputRequest.Amount,
                HashCode = inputRequest.HashCode,
                BlockType = type
            };
        }
    }
}
