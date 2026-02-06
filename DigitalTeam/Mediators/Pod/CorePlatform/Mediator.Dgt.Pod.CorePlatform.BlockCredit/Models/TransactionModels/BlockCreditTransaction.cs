using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.Dgt.Pod.CorePlatform.BlockCredit.Models.TransactionModels
{
    public class BlockCreditTransaction : TransactionObject
    {
        #region InputRequest
        public string HashCode { get; set; }

        public decimal? Amount { get; set; }

        public string Wallet { get; set; }

        public string PaymentTerminalType { get; set; }

        public string GroupType { get; set; }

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


        public static BlockCreditTransaction Create(InputRequest inputRequest, string transactionId, string type , string wallet)
        {
            return new BlockCreditTransaction
            {
                TransactionId = transactionId,
                Amount = inputRequest.Amount,
                HashCode = inputRequest.HashCode,
                Wallet = wallet,
                GroupType = inputRequest.GroupType,
                PaymentTerminalType = inputRequest.PaymentTerminalType,
                BlockType = type
            };
        }
    }
}
