using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.Shaparak.GetCardInformation.End.Models.SubModels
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
    }
}