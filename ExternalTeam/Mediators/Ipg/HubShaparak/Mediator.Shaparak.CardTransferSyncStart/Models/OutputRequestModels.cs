using Mediator.Shaparak.CardTransferSyncStart.Shares.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Shaparak.CardTransferSyncStart.Models
{
    public class OutputRequest

    {
        public string DestinationCardNumber { get; set; }
        public string ClientMobileNumber { get; set; }
        public int ClientData { get; set; }
        public long AuthorizeRefNumber { get; set; }
        public string DesCardName { get; set; }
        public string TransferFromDesc { get; set; }
        public string TransferToDesc { get; set; }
        public string SubAccFrom { get; set; }
        public string SepahTransactionId { get; set; }
        public int MerchantCode { get; set; }
        public int TerminalCode { get; set; }
        public string SourceCardNumber { get; set; }
        public string Pin2 { get; set; }
        public string Cvv2 { get; set; }
        public int ExpireMonth { get; set; }
        public int ExpireYear { get; set; }
        public int Amount { get; set; }
        public TerminalType Terminal { get; set; }
        public string AppName { get; set; }
        public string ClientEmail { get; set; }
        public string ClientIP { get; set; }
        public ulong LoadCard { get; set; }
        public string TransactionId { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;
            return new OutputRequest
            {
                TransactionId = inputRequest.TransactionId,
                SourceCardNumber = inputRequest.SourcePAN,
                DestinationCardNumber = inputRequest.DestinationPAN,
                Amount = inputRequest.Amount.ToString().ToSafeInt(),
                Pin2 = inputRequest.Pin,
                Cvv2 = inputRequest.Cvv2,
                ExpireMonth = inputRequest.ExpierDate.Substring(2, 2).ToSafeInt(),
                ExpireYear = inputRequest.ExpierDate.Substring(0, 2).ToSafeInt(),
                AuthorizeRefNumber = inputRequest.ApprovalCode.ToSafeLong(),
                ClientIP = inputRequest.SourceAddress,
                MerchantCode = inputRequest.AcceptorCode.ToSafeInt(),
                Terminal = TerminalType.INTERNET,
                TerminalCode = inputRequest.TerminalNumber.ToSafeInt(),
                DesCardName = inputRequest.DesCardName,
                ClientMobileNumber = inputRequest.ClientMobileNumber,
                ClientEmail = inputRequest.ClientEmail,
                AppName = inputRequest.AppName,
                TransferFromDesc = inputRequest.TransferFromDesc,
                TransferToDesc = inputRequest.TransferToDesc,
                ClientData = inputRequest.ClientData,
                SubAccFrom = inputRequest.SubAccFrom
            };
        }
    }
}
