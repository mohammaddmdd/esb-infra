using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Shaparak.TransferCardToCard.Start.Helpers;
using Microsoft.Extensions.Logging;

namespace Mediator.Shaparak.TransferCardToCard.Start.Models.SubModels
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
        public static IpgTransaction Create(ILogger logger,IPGInputRequest ipgRequestModel, List<IPGTransferCardDetail> transferCardDetails, DateTime transactionDate, string tdesConfig,long referenceNumber)
        {
            return  new IpgTransaction
            {
                RsCode = 0,
                TransactionId = ipgRequestModel.TransactionId,
                ReferenceNumber = referenceNumber,
                TransactionDate = transactionDate,
                SeqCounter = null,//????????
                Amount = ipgRequestModel.Amount,
                MTerminalType = (long)ipgRequestModel.Terminal,
                TermId = ipgRequestModel.TerminalCode.ToString(),
                MerchantCode = ipgRequestModel.MerchantCode,
                EncryptCardNumber = Cryptography.EncryptTDES(ipgRequestModel.SourceCardNumber, tdesConfig),
                HashedCardNumber = CommonHelpers.HashSha256(ipgRequestModel.SourceCardNumber, logger),
                MaskedCardNumber = CommonHelpers.MaskCardNumber(ipgRequestModel.SourceCardNumber),
                TransactionType = TransactionKind.PayOrder,
                IPGTransferCardDetails = transferCardDetails
            };
        }
    }
}