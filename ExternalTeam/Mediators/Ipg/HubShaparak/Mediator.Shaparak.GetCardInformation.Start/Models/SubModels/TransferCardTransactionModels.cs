using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Globalization;

namespace Mediator.Shaparak.GetCardInformation.Start.Models.SubModels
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
    }
}
