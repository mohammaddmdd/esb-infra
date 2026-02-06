using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Shaparak.GetCardInformation.Start.Shared;
using Mediator.Shaparak.GetCardInformation.Start.Helpers;

namespace Mediator.Shaparak.GetCardInformation.Start.Models.SubModels
{
    public class IPGCardInfoDetail
    {
        public string TransactionId { get; set; }

        public long? ReferenceNumber { get; set; }

        public DateTime? TransactionDate { get; set; }

        public TransactionKind TransactionType { get; set; }

        public long? SwitchTerminalType { get; set; }

        public long? SwitchOriginalTerminalType { get; set; }

        public string Email { get; set; }

        public string AppName { get; set; }

        public string EncryptDestinationPAN { get; set; }

        public string MaskDestinationPAN { get; set; }

        public string HashDestinationPAN { get; set; }

        public string PhoneNumber { get; set; }

        public string UserAgent { get; set; }

        public string DeviceId { get; set; }

        public string Platform { get; set; }

        public string ClientIp { get; set; }

        public string Message { get; set; }

        public static IPGCardInfoDetail Set(DispatcherMessage dispatcherMessage,ShaparakInputRequest shaparakInputRequest, IPGInputRequest inputRequest, ILogger logger, TransactionKind transactionKind, string TDESKey)
        {
            return new IPGCardInfoDetail
            {
                TransactionId = inputRequest.TransactionId,
                ReferenceNumber = shaparakInputRequest.ReferenceNumber.ToSafeLong(),
                TransactionDate = dispatcherMessage.RequestResponse.RequestDateTime,
                TransactionType = transactionKind,
                SwitchTerminalType = Utility.GetSwitchTerminalType((ModernTerminal)shaparakInputRequest.TerminalType),
                SwitchOriginalTerminalType = Utility.GetOriginalTerminalType((ModernTerminal)shaparakInputRequest.TerminalType),
                Email = inputRequest.ClientEmail,
                AppName = inputRequest.AppName,
                EncryptDestinationPAN = Cryptography.EncryptTDES(inputRequest.DestinationCardNumber, TDESKey),
                MaskDestinationPAN = CommonHelpers.MaskCardNumber(inputRequest.DestinationCardNumber),
                HashDestinationPAN = CommonHelpers.HashSha256(inputRequest.DestinationCardNumber, logger),
                PhoneNumber = inputRequest.ClientMobileNumber,
                UserAgent = inputRequest.ClientUserAgent,
                DeviceId = inputRequest.ClientDeviceId,
                Platform = inputRequest.ClientPlatform,
                ClientIp = inputRequest.ClientIP
            };
        }
    }
}