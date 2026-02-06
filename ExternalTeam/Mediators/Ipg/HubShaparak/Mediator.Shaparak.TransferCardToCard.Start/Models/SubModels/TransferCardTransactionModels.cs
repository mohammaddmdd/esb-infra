using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Shaparak.TransferCardToCard.Start.Shared;
using Mediator.Shaparak.TransferCardToCard.Start.Helpers;

namespace Mediator.Shaparak.TransferCardToCard.Start.Models.SubModels
{
    public class IPGTransferCardDetail
    {
        public string TransactionId { get; set; }

        public long? ReferenceNumber { get; set; }

        public DateTime? TransactionDate { get; set; }

        public TransactionKind TransactionType { get; set; }

        public long? SwitchTerminalType { get; set; }

        public long? SwitchOriginalTerminalType { get; set; }

        public string DesCardName { get; set; }

        public string MaskDestinationPAN { get; set; }

        public string EncryptDestinationPAN { get; set; }

        public string HashDestinationPAN { get; set; }

        public int? TransferKind { get; set; }

        public string TransferFromDesc { get; set; }

        public string TransferToDesc { get; set; }

        public string ClientIp { get; set; }

        public string Message { get; set; }

        public static IPGTransferCardDetail Set(DispatcherMessage dispatcherMessage, ShaparakInputRequest shaparakInputRequest, IPGInputRequest inputRequest, ILogger logger, TransactionKind transactionKind, TransferKind transferKind, string TDESKey)
        {
            return new IPGTransferCardDetail
            {
                TransactionId = inputRequest.TransactionId,
                ReferenceNumber = shaparakInputRequest.ReferenceNumber.ToSafeLong(),
                TransactionDate = dispatcherMessage.RequestResponse.RequestDateTime,
                TransactionType = transactionKind,
                SwitchTerminalType = Utility.GetSwitchTerminalType((ModernTerminal)shaparakInputRequest.TerminalType),
                SwitchOriginalTerminalType = Utility.GetOriginalTerminalType((ModernTerminal)shaparakInputRequest.TerminalType),
                EncryptDestinationPAN = Cryptography.EncryptTDES(inputRequest.DestinationCardNumber, TDESKey),
                MaskDestinationPAN = CommonHelpers.MaskCardNumber(inputRequest.DestinationCardNumber),
                HashDestinationPAN = CommonHelpers.HashSha256(inputRequest.DestinationCardNumber, logger),
                TransferKind = (int)transferKind,
                TransferFromDesc = inputRequest.TransferFromDesc,
                TransferToDesc = inputRequest.TransferToDesc,
                DesCardName = inputRequest.DesCardName,
                ClientIp = inputRequest.ClientIP,                
            };
        }
    }
}
