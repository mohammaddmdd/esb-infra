using Mediator.Shaparak.ValidateTransferCardToCardRequest.Shared;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Shaparak.ValidateTransferCardToCardRequest.Models
{
    public class IPGInputRequest
    {
        public string DestinationCardNumber { get; set; }
        public string ClientMobileNumber { get; set; }
        public int ClientData { get; set; }
        public string AuthorizeRefNumber { get; set; }
        public string DesCardName { get; set; }
        public string TransferFromDesc { get; set; }
        public string TransferToDesc { get; set; }
        public string SubAccFrom { get; set; }
        public string SepahTransactionId { get; set; }
        public string MerchantCode { get; set; }
        public string TerminalCode { get; set; }
        public string SourceCardNumber { get; set; }
        public string Pin2 { get; set; }
        public string Cvv2 { get; set; }
        public int ExpireMonth { get; set; }
        public int ExpireYear { get; set; }
        public int Amount { get; set; }
        public IpgTerminalType Terminal { get; set; }
        public string AppName { get; set; }
        public string ClientEmail { get; set; }
        public string ClientIP { get; set; }
        public ulong LoadCard { get; set; }
        public string TransactionId { get; set; }

        public static IPGInputRequest Set(string trxId, Request  request)
        {
            return new IPGInputRequest()
            {
                TransactionId = trxId,
                SourceCardNumber = request.SourceCardNumber,
                DestinationCardNumber = request.DestinationCardNumber,
                Amount = request.Amount,
                Pin2 = request.Pin2,
                Cvv2 = request.Cvv2,
                ExpireMonth = request.ExpireMonth,
                ExpireYear = request.ExpireYear,
                AuthorizeRefNumber = request.AuthorizeRefNumber,
                ClientIP = request.ClientIP,
                TerminalCode = request.TerminalCode,
                MerchantCode = request.MerchantCode,
                Terminal = (IpgTerminalType)request.Terminal.ToSafeInt(),
                DesCardName = "Mock",
                ClientMobileNumber = "09123456789"                
            };
        }

        private static readonly Dictionary<int?, IpgTerminalType> IpgTerminalMapping = new Dictionary<int?, IpgTerminalType>()
            {
            {1 ,IpgTerminalType.Internal},
            {5,IpgTerminalType.Mobile},
            {6,IpgTerminalType.Mobile},
            {7,IpgTerminalType.Mobile}
            };
    }

    public class ShaparakInputRequest
    {
        public string TrackingNumber { get; set; }
        public string SourcePAN { get; set; }
        public string DestinationPAN { get; set; }
        public string Amount { get; set; }
        public string Pin { get; set; }
        public string DecryptedPin { get; set; }
        public bool HaveEncryptionError { get; set; }
        public string Cvv2 { get; set; }
        public string DecryptedCvv2 { get; set; }
        public string ExpiryDate { get; set; }
        public int? SecurityControl { get; set; }
        public string ReferenceNumber { get; set; }
        public string ApprovalCode { get; set; }
        public string SourceAddress { get; set; }
        public int? Localization { get; set; }
        public string AcceptorCode { get; set; }
        public string TerminalNumber { get; set; }
        public int? TerminalType { get; set; }
    }
}
