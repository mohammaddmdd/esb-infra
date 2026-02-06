using Mediator.Shaparak.TransferCardToCard.Start.Shared;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Net;

namespace Mediator.Shaparak.TransferCardToCard.Start.Models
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

        public static IPGInputRequest Set(string trxId, ShaparakInputRequest requestItem, int amount, string month, string year, string merchantCode)
        {
            return new IPGInputRequest()
            {
                TransactionId = trxId,
                SourceCardNumber = requestItem.SourcePAN,
                DestinationCardNumber = requestItem.DestinationPAN,
                Amount = amount,
                Pin2 = requestItem.Pin,
                Cvv2 = requestItem.Cvv2,
                ExpireMonth = Convert.ToInt32(month),
                ExpireYear = Convert.ToInt32(year),
                AuthorizeRefNumber = requestItem.ApprovalCode,
                ClientIP = requestItem.SourceAddress,
                TerminalCode = requestItem.TerminalNumber,// Convert.ToInt32(requestItem.TerminalNumber),
                MerchantCode = merchantCode,
                Terminal = IpgTerminalMapping.GetValue(requestItem.TerminalType),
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

        public void ParametersOutOfRangeValidation()
        {
            if (TerminalType != null && !Enum.IsDefined(typeof(TerminalType), TerminalType))
                throw new Exception("Invalid terminalType");
            if (Localization != null && !Enum.IsDefined(typeof(LanguageEnum), Localization))
                throw new Exception("Invalid localization");
            if (SecurityControl != null && !Enum.IsDefined(typeof(SecurityControlType),SecurityControl))
                throw new Exception("Invalid securityControl");
        }
        public void ValidateRequest(List<Errors> errorList)
        {
            var validationList = new List<(string paramName, string paramValue, string message, int errorCode)>();
            var emptyMandatoryParameterMessage = "The required parameter hasn't value"; var emptyMandatoryParameterErrorCode = 1;
            var invalidLenghtMessage = "Invalid input data lenght"; var invalidLenghtErrorCode = 17;
            var invalidDigitMessage = "Incorrect format or check digit"; var invalidDigitErrorCode = 2;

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
            //else if (!IsValidCard(SourcePAN, firstBin, secondBin))
            //    validationList.Add(("sourcePAN", SourcePAN, "SourcePAN does not belong to the source bank", 5));
            //else if (isShaparakTest && SourcePAN== shaparakSourcePAN[2])
            //    validationList.Add(("sourcePAN", SourcePAN, "Card number is not available", 6));

            if (string.IsNullOrEmpty(DestinationPAN))
                validationList.Add(("destinationPAN", DestinationPAN, emptyMandatoryParameterMessage, emptyMandatoryParameterErrorCode));
            else if (DestinationPAN.Length < 16 || DestinationPAN.Length > 19)
                validationList.Add(("destinationPAN", DestinationPAN, invalidLenghtMessage, invalidLenghtErrorCode));
            else if (!DestinationPAN.All(char.IsDigit))
                validationList.Add(("destinationPAN", DestinationPAN, invalidDigitMessage, invalidDigitErrorCode));
            //else if (isShaparakTest && DestinationPAN == shaparakDestinationPAN[0])
            //    validationList.Add(("destinationPAN", DestinationPAN, "Card number is not available", 6));

            if (string.IsNullOrEmpty(Amount))
                validationList.Add(("amount", "", emptyMandatoryParameterMessage, emptyMandatoryParameterErrorCode));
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
            //else if (isShaparakTest && !shaparakAcceptorCode.Contains(AcceptorCode))
            //    validationList.Add(("acceptorCode", AcceptorCode, "Acceptor not found", 6));

            if (string.IsNullOrEmpty(TerminalNumber))
                validationList.Add(("terminalNumber", TerminalNumber, emptyMandatoryParameterMessage, emptyMandatoryParameterErrorCode));
            else if (TerminalNumber.Length != 8)
                validationList.Add(("terminalNumber", TerminalNumber, invalidLenghtMessage, invalidLenghtErrorCode));
            else if (!TerminalNumber.All(char.IsLetterOrDigit))
                validationList.Add(("terminalNumber", TerminalNumber, invalidDigitMessage, invalidDigitErrorCode));
            //else if (isShaparakTest && !shaparakTerminalNumber.Contains(TerminalNumber))
            //    validationList.Add(("terminalNumber", TerminalNumber, "Terminal not found", 6));

            if (TerminalType == null)
                validationList.Add(("terminalType", null, emptyMandatoryParameterMessage, emptyMandatoryParameterErrorCode));
            else if (TerminalType.ToString().Length != 1)
                validationList.Add(("terminalType", TerminalType.ToString(), invalidLenghtMessage, invalidLenghtErrorCode));
            //else if (isShaparakTest && !shaparakterminalType.Contains(TerminalType.ToSafeString()))
            //    validationList.Add(("terminalType", TerminalType.ToString(), "Invalid terminalType", 4));

            if (SecurityControl == (int)SecurityControlType.Unencrypted)
            {
                if (string.IsNullOrEmpty(Pin))
                    validationList.Add(("pin", "", emptyMandatoryParameterMessage, emptyMandatoryParameterErrorCode));
                else if (Pin.Length < 5 || Pin.Length > 12)
                    validationList.Add(("pin", Pin, invalidLenghtMessage, invalidLenghtErrorCode));
                else if (!Pin.All(char.IsDigit))
                    validationList.Add(("pin", Pin, invalidDigitMessage, invalidDigitErrorCode));
            }
            else
            {
                if (string.IsNullOrEmpty(Pin) && SecurityControl == (int)SecurityControlType.PinEncrypted)
                    validationList.Add(("pin", Pin, emptyMandatoryParameterMessage, emptyMandatoryParameterErrorCode));
                else if (!HaveEncryptionError)
                    if (string.IsNullOrEmpty(DecryptedPin) || DecryptedPin.ToLower() == "null")
                        validationList.Add(("pinCryptogram", Pin, emptyMandatoryParameterMessage, emptyMandatoryParameterErrorCode));
                    else if (DecryptedPin.Length < 5 || DecryptedPin.Length > 12)
                        validationList.Add(("pinCryptogram", Pin, invalidLenghtMessage, invalidLenghtErrorCode));
                    else if (!DecryptedPin.All(char.IsDigit))
                        validationList.Add(("pinCryptogram", Pin, invalidDigitMessage, invalidDigitErrorCode));
                Pin = DecryptedPin;

            }

            if (SecurityControl == (int)SecurityControlType.Encrypted)
            {
                if (string.IsNullOrEmpty(Cvv2))
                    validationList.Add(("cvv2", "", emptyMandatoryParameterMessage, emptyMandatoryParameterErrorCode));
                else if (!HaveEncryptionError)
                    if (string.IsNullOrEmpty(DecryptedCvv2) || DecryptedCvv2.ToLower() == "null")
                        validationList.Add(("cvv2Cryptogram", Cvv2, emptyMandatoryParameterMessage, emptyMandatoryParameterErrorCode));
                    else if (DecryptedCvv2.Length < 3 || DecryptedCvv2.Length > 4)
                        validationList.Add(("cvv2Cryptogram", Cvv2, invalidLenghtMessage, invalidLenghtErrorCode));
                    else if (!DecryptedCvv2.All(char.IsDigit))
                        validationList.Add(("cvv2Cryptogram", Cvv2, invalidDigitMessage, invalidDigitErrorCode));
                //else if (isShaparakTest && ((SourcePAN == shaparakSourcePAN.First() && DecryptedCvv2 != shaparakCvv2.First()) || (SourcePAN == shaparakSourcePAN.Last() && DecryptedCvv2 != shaparakCvv2.Last()) || (SourcePAN == shaparakSourcePAN[1] && DecryptedCvv2 != shaparakCvv2[1])))
                //    validationList.Add(("cvv2Cryptogram", Cvv2, "Card is not valid", 16));

                Cvv2 = DecryptedCvv2;
            }
            else
            {
                if (string.IsNullOrEmpty(Cvv2))
                    validationList.Add(("cvv2", "", emptyMandatoryParameterMessage, emptyMandatoryParameterErrorCode));
                else if (Cvv2.Length < 3 || Cvv2.Length > 4)
                    validationList.Add(("cvv2", Cvv2, invalidLenghtMessage, invalidLenghtErrorCode));
                else if (!Cvv2.All(char.IsDigit))
                    validationList.Add(("cvv2", Cvv2, invalidDigitMessage, invalidDigitErrorCode));
                //else if (isShaparakTest && ((SourcePAN == shaparakSourcePAN.First() && Cvv2 != shaparakCvv2.First()) || (SourcePAN == shaparakSourcePAN.Last() && Cvv2 != shaparakCvv2.Last()) || (SourcePAN == shaparakSourcePAN.ToArray()[1] && Cvv2 != shaparakCvv2.ToArray()[1])))
                //    validationList.Add(("cvv2", Cvv2, "Card is not valid", 16));
            }

            if (string.IsNullOrEmpty(ExpiryDate))
                validationList.Add(("expiryDate", ExpiryDate, emptyMandatoryParameterMessage, emptyMandatoryParameterErrorCode));
            else if (ExpiryDate.Length != 4)
                validationList.Add(("expiryDate", ExpiryDate, invalidLenghtMessage, invalidLenghtErrorCode));
            else if (!ExpiryDate.All(char.IsDigit) || int.Parse(ExpiryDate.Substring(2, 2)) > 12)
                validationList.Add(("expiryDate", ExpiryDate, invalidDigitMessage, invalidDigitErrorCode));
            //else if (isShaparakTest && ((SourcePAN == shaparakSourcePAN.First() && ExpiryDate != shaparakExpiryDate.First()) || (SourcePAN == shaparakSourcePAN.Last() && ExpiryDate != shaparakExpiryDate.Last()) || (SourcePAN == shaparakSourcePAN.ToArray()[1] && ExpiryDate != shaparakExpiryDate.ToArray()[1])))
            //    validationList.Add(("expiryDate", ExpiryDate, "Card is not valid", 16));
            //else if (isShaparakTest && SourcePAN == shaparakSourcePAN.Last() && ExpiryDate == shaparakExpiryDate.Last())
            //    validationList.Add(("expiryDate", ExpiryDate, "The card has been expired", 19));


            if (SecurityControl == null)
                validationList.Add(("securityControl", "", emptyMandatoryParameterMessage, emptyMandatoryParameterErrorCode));
            else if (SecurityControl.ToString().Length != 1)
                validationList.Add(("securityControl", SecurityControl.ToString(), invalidLenghtMessage, invalidLenghtErrorCode));

            if (string.IsNullOrEmpty(ApprovalCode))
                validationList.Add(("approvalCode", ApprovalCode, emptyMandatoryParameterMessage, emptyMandatoryParameterErrorCode));
            else if (ApprovalCode.Length < 8 || ApprovalCode.Length > 64)
                validationList.Add(("approvalCode", ApprovalCode, invalidLenghtMessage, invalidLenghtErrorCode));
            else if (!ApprovalCode.All(char.IsDigit))
                validationList.Add(("approvalCode", ApprovalCode, invalidDigitMessage, invalidDigitErrorCode));

            if (validationList.Count > 0)
                errorList.AddRange(FillErrorObject(validationList.ToList()));

        }

        private static List<Errors> FillErrorObject(List<(string paramName, string paramValue, string message, int errorCode)> validationList)
        {
            return validationList.Select(x => Errors.Create(x.errorCode, x.message, string.Empty, x.paramValue, x.paramName)).ToList();
        }
    }
}
