

using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.IpgApi.TransferCardToCard.Models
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
        public string MerchantCode { get; set; }
        public string TerminalCode { get; set; }
        public string SourceCardNumber { get; set; }
        public string Pin2 { get; set; }
        public string Cvv2 { get; set; }
        public int ExpireMonth { get; set; }
        public int ExpireYear { get; set; }
        public int Amount { get; set; }
        public string Terminal { get; set; }
        public string AppName { get; set; }
        public string ClientEmail { get; set; }
        public string ClientIP { get; set; }
        public ulong LoadCard { get; set; }
        public string TransactionId { get; set; }
        public static OutputRequest Create(InputRequest inputRequest, string ipgReferenceNumber = null)
        {
            if (inputRequest is null) return null;
            return new OutputRequest()
            {
                Amount = inputRequest.Amount,
                AppName = inputRequest.AppName,
                AuthorizeRefNumber = !string.IsNullOrWhiteSpace(ipgReferenceNumber) ? Convert.ToInt64(ipgReferenceNumber) : inputRequest.AuthorizeRefNumber,
                ClientData = inputRequest.ClientData,
                ClientEmail = inputRequest.ClientEmail,
                ClientIP = inputRequest.ClientIP,
                ClientMobileNumber = inputRequest.ClientMobileNumber,
                Cvv2 = inputRequest.Cvv2,
                DesCardName = inputRequest.DesCardName,
                DestinationCardNumber = inputRequest.DestinationCardNumber,
                ExpireMonth = inputRequest.ExpireMonth,
                ExpireYear = inputRequest.ExpireYear,
                LoadCard = inputRequest.LoadCard,
                MerchantCode = inputRequest.MerchantCode.ToSafeString(),
                Pin2 = inputRequest.Pin2,
                SepahTransactionId = inputRequest.SepahTransactionId,
                SourceCardNumber = inputRequest.SourceCardNumber,
                SubAccFrom = inputRequest.SubAccFrom,
                Terminal = inputRequest.Terminal,
                TerminalCode = inputRequest.TerminalCode.ToSafeString(),
                TransactionId = inputRequest.TransactionId,
                TransferFromDesc = inputRequest.TransferFromDesc,
                TransferToDesc = inputRequest.TransferToDesc
            };
        }
    }
}
