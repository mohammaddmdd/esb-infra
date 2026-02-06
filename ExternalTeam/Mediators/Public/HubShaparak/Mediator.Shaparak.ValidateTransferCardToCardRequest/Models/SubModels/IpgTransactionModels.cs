using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.Shaparak.ValidateTransferCardToCardRequest.Models.SubModels
{
    [Serializable]
    public partial class IpgTransaction : TransactionObject
    {
        public string TransactionId { get; set; }

        public long? ReferenceNumber { get; set; }

        public DateTime? TransactionDate { get; set; }

        public TransactionKind TransactionType { get; set; }

        public bool IsSuccess { get; set; }

        public long? SeqCounter { get; set; }

        public decimal? Amount { get; set; }

        public int? RsCode { get; set; }

        public string Message { get; set; }

        public long? MTerminalType { get; set; }

        public string TermId { get; set; }

        public string MerchantCode { get; set; }

        public string UnqReferenceNumber { get; set; }

        public string MaskedCardNumber { get; set; }

        public string HashedCardNumber { get; set; }

        public string EncryptCardNumber { get; set; }

        public List<IPGTransferCardDetail> IPGTransferCardDetails { get; set; }
    }
}