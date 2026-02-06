namespace Mediator.IpgApi.GetCardInformation.Models
{
    public class OutputRequest
    {
        public string DestinationCardNumber { get; set; }

        public string ClientUserAgent { get; set; }

        public string ClientDeviceId { get; set; }

        public string ClientPlatform { get; set; }

        public string ClientMobileNumber { get; set; }

        public string MerchantCode { get; set; }

        public string TerminalCode { get; set; }

        public string SourceCardNumber { get; set; }

        public string Pin2 { get; set; }

        public string Cvv2 { get; set; }

        public string ExpireMonth { get; set; }

        public string ExpireYear { get; set; }

        public int Amount { get; set; }

        public int Terminal { get; set; }

        public string AppName { get; set; }

        public string ClientEmail { get; set; }

        public string ClientIP { get; set; }

        public ulong LoadCard { get; set; }

        public string TransactionId { get; set; }

        public static OutputRequest Set(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequest
            {
                DestinationCardNumber = inputRequest.DestinationCardNumber,
                ClientUserAgent = inputRequest.ClientUserAgent,
                ClientDeviceId = inputRequest.ClientDeviceId,
                ClientPlatform = inputRequest.ClientPlatform,
                ClientMobileNumber = inputRequest.ClientMobileNumber,
                MerchantCode = inputRequest.MerchantCode,
                TerminalCode = inputRequest.TerminalCode,
                SourceCardNumber = inputRequest.SourceCardNumber,
                Pin2 = inputRequest.Pin2,
                Cvv2 = inputRequest.Cvv2,
                ExpireMonth = inputRequest.ExpireMonth,
                ExpireYear = inputRequest.ExpireYear,
                Amount = inputRequest.Amount,
                Terminal = inputRequest.Terminal,
                AppName = inputRequest.AppName,
                ClientEmail = inputRequest.ClientEmail,
                ClientIP = inputRequest.ClientIP,
                LoadCard = inputRequest.LoadCard,
                TransactionId = inputRequest.TransactionId
            };
        }
    }
}
