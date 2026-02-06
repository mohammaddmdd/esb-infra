using Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Shared;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Models.TransactionModels
{
    public class PodSettlementIssueDocTransaction : TransactionObject
    {
        #region InputRequest

        public string UserId { get; set; }

        public string SourceToolId { get; set; }

        public decimal? Amount { get; set; }

        public string ToolCode { get; set; }

        public string DestinationToolId { get; set; }

        public string PaymentId { get; set; }

        public string OriginalTransactionId { get; set; }

        public string EndToEndId { get; set; }

        public string DetailType { get; set; }

        public string PodSettlementType { get; set; }

        public string Token { get; set; }

        public string GuildCode{ get; set; }


        #endregion

        #region Response

        public long? SettlementId { get; set; }

        public string ReferenceNumber { get; set; }

        public string SettlementStatus { get; set; }

        public DateTime? DoneDate { get; set; }

        #endregion

        public string InsertType { get; set; }

        public string TransactionId { get; set; }

        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public DateTime? InsertDate { get; set; }

        public string ErrorCode { get; set; }

        public string TransactionType { get; set; }

        public string Message { get; set; }

        public string RequestZone { get; set; }

        public string EndPointAddress { get; set; }


        public static PodSettlementIssueDocTransaction Create(InputRequest inputRequest, string transactionId /*, string token*/)
        {
            return new PodSettlementIssueDocTransaction
            {
                TransactionId = transactionId,
                Amount = inputRequest.Amount,
                DestinationToolId = inputRequest.DestinationToolId,
                PaymentId = inputRequest.PaymentId,
                UserId = inputRequest.UserId,
                ToolCode = inputRequest.ToolCode,
                OriginalTransactionId = inputRequest.OriginalTransactionId,
                EndToEndId = inputRequest.EndToEndId,
                PodSettlementType = SettlementType.Complete.ToString(),
                DetailType = inputRequest.DetailType,
                InsertType = ConstVariables.InsertType,
               // Token = token,
                GuildCode = inputRequest.GuildCode ,
                SourceToolId = inputRequest.SourceIban

            };
        }

    }
}
