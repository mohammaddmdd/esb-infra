using Mediator.Ex.Shaparak.CardHolderNumberVerification.Helpers;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Mediator.Ex.Shaparak.CardHolderNumberVerification.Models
{
    public class OutputRequest
    {
        [JsonProperty("trackingNumber")]
        public string TrackingNumber { get; set; }

        [JsonProperty("sourcePAN")]
        public string SourcePan { get; set; }

        [JsonProperty("cellphoneNumber")]
        public string CellphoneNumber { get; set; }

        [JsonProperty("destinationPAN")]
        public string DestinationPan { get; set; }

        [JsonProperty("amount")]
        public long Amount { get; set; }

        [JsonProperty("transactionType")]
        public int TransactionType { get; set; }

        [JsonProperty("acceptorCode")]
        public string AcceptorCode { get; set; }

        [JsonProperty("terminalNumber")]
        public string TerminalNumber { get; set; }

        [JsonProperty("terminalType")]
        public int TerminalType { get; set; }

        [JsonProperty("rrn")]
        public string Rrn { get; set; }

        [JsonProperty("stan")]
        public int? Stan { get; set; }

        [JsonProperty("accessAddress")]
        public string AccessAddress { get; set; }

        [JsonProperty("securityType")]
        public int SecurityType { get; set; }

        [JsonProperty("securityFactor")]
        public string SecurityFactor { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, int securityType, string privateKey,ILogger logger)
        {
            return new OutputRequest
            {
                AcceptorCode = inputRequest.AcceptorCode,
                AccessAddress = inputRequest.AccessAddress,
                Amount = inputRequest.Amount,
                CellphoneNumber = inputRequest.CellphoneNumber,
                DestinationPan = inputRequest.DestinationPan,
                Rrn = inputRequest.Rrn,
                SecurityFactor = CreateSecurityFactor(inputRequest, privateKey,logger),
                SecurityType = securityType,
                SourcePan = inputRequest.SourcePan,
                Stan = inputRequest.Stan,
                TerminalNumber = inputRequest.TerminalNumber,
                TerminalType = inputRequest.TerminalType,
                TrackingNumber = inputRequest.TrackingNumber,
                TransactionType = inputRequest.TransactionType
            };
        }

        public static OutputRequest Create(InputRequest inputRequest, int securityType)
        {
            return new OutputRequest
            {
                AcceptorCode = inputRequest.AcceptorCode,
                AccessAddress = inputRequest.AccessAddress,
                Amount = inputRequest.Amount,
                CellphoneNumber = inputRequest.CellphoneNumber,
                DestinationPan = inputRequest.DestinationPan,
                Rrn = inputRequest.Rrn,
                SourcePan = inputRequest.SourcePan,
                SecurityType = securityType,
                Stan = inputRequest.Stan,
                TerminalNumber = inputRequest.TerminalNumber,
                TerminalType = inputRequest.TerminalType,
                TrackingNumber = inputRequest.TrackingNumber,
                TransactionType = inputRequest.TransactionType
            };
        }

        #region PrivateMethods

        private static string CreateSecurityFactor(InputRequest inputRequest, string privateKey, ILogger logger)
        {
            var forSign = $"{inputRequest.TrackingNumber}|{inputRequest.SourcePan}|{inputRequest.DestinationPan}|{inputRequest.Amount}|{inputRequest.TransactionType}|{inputRequest.AcceptorCode}|{inputRequest.TerminalNumber}|{inputRequest.TerminalType}|{inputRequest.AccessAddress}|{inputRequest.Rrn}|{inputRequest.Stan}|{inputRequest.CellphoneNumber}|";
            return CommonHelper.SignData(forSign, privateKey, logger);
        }
        
        #endregion
    }
}
