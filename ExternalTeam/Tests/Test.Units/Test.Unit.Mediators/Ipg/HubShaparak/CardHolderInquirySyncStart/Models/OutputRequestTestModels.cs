using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Ipg.HubShaparak.CardHolderInquirySyncStart.Shared;

namespace Test.Unit.Mediators.Ipg.HubShaparak.CardHolderInquirySyncStart.Models
{
    public class OutputRequestTest
    {
        public string DestinationCardNumber { get; set; }
        public string ClientUserAgent { get; set; }
        public string ClientDeviceId { get; set; }
        public string ClientPlatform { get; set; }
        public string ClientMobileNumber { get; set; }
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

        public static OutputRequestTest Set(InputRequestTest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequestTest
            {
                TransactionId = inputRequest.TransactionId,
                SourceCardNumber = inputRequest.SourcePAN,
                DestinationCardNumber = inputRequest.DestinationPAN,
                Amount = inputRequest.Amount.ToString().ToSafeInt(),
                ClientIP = inputRequest.SourceAddress,
                MerchantCode = inputRequest.AcceptorCode.ToSafeInt(),
                Terminal = TerminalType.INTERNET,
                TerminalCode = inputRequest.TerminalNumber.ToSafeInt(),
                ClientMobileNumber = inputRequest.ClientMobileNumber,
                Cvv2 = "197",
                Pin2 = "51214",
                ExpireMonth = 5,
                ExpireYear = 0,
                AppName = inputRequest.AppName,
                ClientDeviceId = inputRequest.ClientDeviceId,
                ClientEmail = inputRequest.ClientEmail,
                ClientPlatform = inputRequest.ClientPlatform,
                ClientUserAgent = inputRequest.ClientUserAgent
            };
        }
    }
}
