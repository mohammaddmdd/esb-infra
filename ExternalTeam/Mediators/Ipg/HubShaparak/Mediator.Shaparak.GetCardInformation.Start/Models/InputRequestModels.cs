using Mediator.Shaparak.GetCardInformation.Start.Shared;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Shaparak.GetCardInformation.Start.Helpers;
using System.Net;

namespace Mediator.Shaparak.GetCardInformation.Start.Models
{
    public class IPGInputRequest
    {
        public string DestinationCardNumber { get; set; }
        public string ClientUserAgent { get; set; }
        public string ClientDeviceId { get; set; }
        public string ClientPlatform { get; set; }
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string ClientMobileNumber { get; set; }
        public string MerchantCode { get; set; }
        public string TerminalCode { get; set; }
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string SourceCardNumber { get; set; }
        public string Pin2 { get; set; }
        public string Cvv2 { get; set; }
        public string ExpireMonth { get; set; }
        public string ExpireYear { get; set; }
        public int Amount { get; set; }
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public IpgTerminalType Terminal { get; set; }
        public string AppName { get; set; }
        public string ClientEmail { get; set; }
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string ClientIP { get; set; }
        public ulong LoadCard { get; set; }
        public string TransactionId { get; set; }

        public static IPGInputRequest Set(string trxId, ShaparakInputRequest requestItem, int amount, string merchantCode, string clientName)
        {
            return new IPGInputRequest()
            {
                TransactionId = trxId,
                SourceCardNumber = requestItem.SourcePAN,
                DestinationCardNumber = requestItem.DestinationPAN,
                Amount = amount,
                ClientIP = requestItem.SourceAddress,
                MerchantCode = merchantCode,
                Terminal = IpgTerminalMapping.GetValue(requestItem.TerminalType),
                TerminalCode = requestItem.TerminalNumber,
                ClientMobileNumber = "09123456789",
                Cvv2 = "197",
                Pin2 = "51214",
                ExpireMonth = "05",
                ExpireYear = "00",
                AppName = clientName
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
        public string ReferenceNumber { get; set; }
        public string SourceAddress { get; set; }
        public int? Localization { get; set; }
        public string AcceptorCode { get; set; }
        public string TerminalNumber { get; set; }
        public int? TerminalType { get; set; }

        public void ParametersOutOfRangeValidation()
        {
            if (TerminalType != null && !Enum.IsDefined(typeof(TerminalType), TerminalType))
                throw new Exception("Invalid terminalType");
            if (Localization != null && !Enum.IsDefined(typeof(LanguageEnum), Localization))
                throw new Exception("Invalid localization");
        }
        public void ValidateRequest(DispatcherMessage dispatcherMessage, IRequestManager requestManager, List<Errors> errorList)
        {
            List<(string paramName, string paramValue, string message, int errorCode)> validationList = new List<(string paramName, string paramValue, string message, int errorCode)>();

            var emptyMandatoryParameterMessage = "The required parameter hasn't value"; var emptyMandatoryParameterErrorCode = 1;
            var invalidLenghtMessage = "Invalid input data lenght"; var invalidLenghtErrorCode = 17;
            var invalidDigitMessage = "Incorrect format or check digit"; var invalidDigitErrorCode = 2;

            var firstBin = dispatcherMessage.ApiOptions["FirstBin"];
            var secondBin = dispatcherMessage.ApiOptions["SecondBin"];
            var edqamBins = dispatcherMessage.ApiOptions["EdqamBins"].SplitString(",");
            var isShaparakTest = dispatcherMessage.ApiOptions["IsShaparakTest"].ToSafeBool();
            var shaparakAcceptorCode = dispatcherMessage.ApiOptions["ShaparakAcceptorCode"].Split(',').ToList();
            var shaparakTerminalNumber = dispatcherMessage.ApiOptions["ShaparakTerminalNumber"].Split(',').ToList();
            var shaparakSourcePAN = dispatcherMessage.ApiOptions["ShaparakSourcePAN"].Split(',').ToList();
            var shaparakterminalType = dispatcherMessage.ApiOptions["ShaparakTerminalType"].Split(',').ToList();

            if (string.IsNullOrEmpty(TrackingNumber))
                validationList.Add(("trackingNumber", TrackingNumber, emptyMandatoryParameterMessage, emptyMandatoryParameterErrorCode));
            else if (TrackingNumber.Length < 8 || TrackingNumber.Length > 64)
                validationList.Add(("trackingNumber", TrackingNumber, invalidLenghtMessage, invalidLenghtErrorCode));
            else if (!TrackingNumber.All(c => char.IsLetterOrDigit(c) || c == '_' || c == '-' || c == '.' || c == ':'))
                validationList.Add(("trackingNumber", TrackingNumber, invalidDigitMessage, invalidDigitErrorCode));

            if (string.IsNullOrEmpty(SourcePAN))
                validationList.Add(("sourcePAN", SourcePAN, emptyMandatoryParameterMessage, emptyMandatoryParameterErrorCode));
            else if (SourcePAN.Length < 16 || SourcePAN.Length > 19)
                validationList.Add(("sourcePAN", SourcePAN, invalidLenghtMessage, invalidLenghtErrorCode));
            else if (!SourcePAN.All(char.IsDigit))
                validationList.Add(("sourcePAN", SourcePAN, invalidDigitMessage, invalidDigitErrorCode));
            else if (!CommonHelpers.IsValidCard(SourcePAN, firstBin, secondBin, edqamBins))
                validationList.Add(("sourcePAN", SourcePAN, "SourcePAN does not belong to the source bank", 5));
            else if (isShaparakTest && !shaparakSourcePAN.Contains(SourcePAN))
                validationList.Add(("sourcePAN", SourcePAN, "Card number is not available", 6));

            if (string.IsNullOrEmpty(DestinationPAN))
                validationList.Add(("destinationPAN", DestinationPAN, emptyMandatoryParameterMessage, emptyMandatoryParameterErrorCode));
            else if (DestinationPAN.Length < 16 || DestinationPAN.Length > 19)
                validationList.Add(("destinationPAN", DestinationPAN, invalidLenghtMessage, invalidLenghtErrorCode));
            else if (!DestinationPAN.All(char.IsDigit))
                validationList.Add(("destinationPAN", DestinationPAN, invalidDigitMessage, invalidDigitErrorCode));
            else if (isShaparakTest && DestinationPAN == "5022291057188953")
                validationList.Add(("destinationPAN", DestinationPAN, "Card number is not available", 6));

            if (string.IsNullOrEmpty(Amount))
                validationList.Add(("amount", Amount, emptyMandatoryParameterMessage, emptyMandatoryParameterErrorCode));
            else if (Amount.Length > 12 || long.Parse(Amount) < 1)
                validationList.Add(("amount", Amount.ToString(), "Invalid amount", invalidLenghtErrorCode));

            if (!string.IsNullOrEmpty(ReferenceNumber) && (ReferenceNumber.Length < 1 || ReferenceNumber.Length > 30))
                validationList.Add(("referenceNumber", ReferenceNumber, invalidLenghtMessage, invalidLenghtErrorCode));
            else if (!string.IsNullOrEmpty(ReferenceNumber) && !ReferenceNumber.All(char.IsDigit))
                validationList.Add(("referenceNumber", ReferenceNumber, invalidDigitMessage, invalidDigitErrorCode));

            if (string.IsNullOrEmpty(SourceAddress))
                validationList.Add(("sourceAddress", SourceAddress, emptyMandatoryParameterMessage, emptyMandatoryParameterErrorCode));
            else if (SourceAddress.Length < 7 || SourceAddress.Length > 15)
                validationList.Add(("sourceAddress", SourceAddress, invalidLenghtMessage, invalidLenghtErrorCode));
            else if (!IPAddress.TryParse(SourceAddress, out _) || (SourceAddress.Contains(".") && (SourceAddress.Length - SourceAddress.Replace(".", "").Length) != 3))
                validationList.Add(("sourceAddress", SourceAddress, "Invalid sourceAddress", 2));

            if (Localization == null)
                validationList.Add(("localization", "", emptyMandatoryParameterMessage, emptyMandatoryParameterErrorCode));
            else if (Localization.ToString().Length != 1)
                validationList.Add(("localization", Localization.ToString(), invalidLenghtMessage, invalidLenghtErrorCode));

            if (string.IsNullOrEmpty(AcceptorCode))
                validationList.Add(("acceptorCode", AcceptorCode, emptyMandatoryParameterMessage, emptyMandatoryParameterErrorCode));
            else if (AcceptorCode.Length != 15)
                validationList.Add(("acceptorCode", AcceptorCode, invalidLenghtMessage, invalidLenghtErrorCode));
            else if (!AcceptorCode.All(char.IsLetterOrDigit))
                validationList.Add(("acceptorCode", AcceptorCode, invalidDigitMessage, invalidDigitErrorCode));
            else if (isShaparakTest && !shaparakAcceptorCode.Contains(AcceptorCode))
                validationList.Add(("acceptorCode", AcceptorCode, "Acceptor not found", 6));


            if (string.IsNullOrEmpty(TerminalNumber))
                validationList.Add(("terminalNumber", TerminalNumber, emptyMandatoryParameterMessage, emptyMandatoryParameterErrorCode));
            else if (TerminalNumber.Length != 8)
                validationList.Add(("terminalNumber", TerminalNumber, invalidLenghtMessage, invalidLenghtErrorCode));
            else if (!TerminalNumber.All(char.IsLetterOrDigit))
                validationList.Add(("terminalNumber", TerminalNumber, invalidDigitMessage, invalidDigitErrorCode));
            else if (isShaparakTest && !shaparakTerminalNumber.Contains(TerminalNumber))
                validationList.Add(("terminalNumber", TerminalNumber, "Terminal not found", 6));


            if (TerminalType == null)
                validationList.Add(("terminalType", "", emptyMandatoryParameterMessage, emptyMandatoryParameterErrorCode));
            else if (TerminalType.ToString().Length != 1)
                validationList.Add(("terminalType", TerminalType.ToString(), invalidLenghtMessage, invalidLenghtErrorCode));
            else if (isShaparakTest && !shaparakterminalType.Contains(TerminalType.ToSafeString()))
                validationList.Add(("terminalType", TerminalType.ToString(), "Invalid terminalType", 4));

            if (validationList.Count > 0)
            {
                errorList.AddRange(validationList.Select(x => Errors.Create(x.errorCode, x.message, extraData: string.Empty, originalValue: x.paramValue, referenceName: x.paramName)).ToList());
            }
        }
    }
}
