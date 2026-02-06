using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Globalization;
using Microsoft.Extensions.Logging;
using Mediator.Shaparak.GetCardInformation.Start.Helpers;
using Serilog.Core;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Shaparak.GetCardInformation.Start.Models.SubModels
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

        public List<IPGCardInfoDetail> IPGCardInfoDetails { get; set; }

        public List<IPGTransferCardDetail> IPGTransferCardDetails { get; set; }

        public static IpgTransaction Create(IPGInputRequest ipgRequestModel, ILogger logger, List<IPGCardInfoDetail> cardInfoDetails, long referenceNumber, DateTime requestDateTime, string tdesKey)
        {
            return new IpgTransaction
            {
                RsCode = 0,
                TransactionId = ipgRequestModel.TransactionId,
                ReferenceNumber = referenceNumber,
                TransactionDate = requestDateTime,
                SeqCounter = null,  // ????????                                     
                MTerminalType = (long)ipgRequestModel.Terminal,
                TermId = ipgRequestModel.TerminalCode,
                MerchantCode = ipgRequestModel.MerchantCode,
                EncryptCardNumber = Cryptography.EncryptTDES(ipgRequestModel.SourceCardNumber, tdesKey),
                HashedCardNumber = CommonHelpers.HashSha256(ipgRequestModel.SourceCardNumber, logger),
                MaskedCardNumber = CommonHelpers.MaskCardNumber(ipgRequestModel.SourceCardNumber),
                TransactionType = TransactionKind.CardInformation,
                IPGCardInfoDetails = cardInfoDetails
            };
        }
    }
}