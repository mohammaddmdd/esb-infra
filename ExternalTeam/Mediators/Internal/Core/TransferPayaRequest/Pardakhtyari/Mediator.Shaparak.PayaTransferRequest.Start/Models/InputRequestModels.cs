using System;
using System.Linq;
using System.Collections.Generic;
using Mediator.Shaparak.PayaTransferRequest.Start.Shared;
using Mediator.Shaparak.PayaTransferRequest.Start.Helpers;
using Mediator.Shaparak.PayaTransferRequest.Start.Models.SubModels;

namespace Mediator.Shaparak.PayaTransferRequest.Start.Models
{
    public class InputRequest
    {
        public string SourceIban { get; set; }

        public string TransferType { get; set; }

        public string TransactionDate { get; set; }

        public string TrackingNumber { get; set; }

        public string ReferenceNumber { get; set; }

        public string Amount { get; set; }

        public string DestinationIban { get; set; }

        public string OwnerName { get; set; }

        public string OwnerNationalId { get; set; }

        public string Description { get; set; }

        public string TransactionId { get; set; }

        public List<Error> Validate(string sourceBankId)
        {
            var validationList = new List<InputValidation>();

            var emptyMandatoryParameterErrorCode = 1;
            var emptyMandatoryParameterMessage = "The required parameter hasn't value";

            var invalidLenghtErrorCode = 5;
            var invalidLenghtMessage = "Invalid input data lenght";

            var invalidDigitErrorCode = 2;
            var invalidDigitMessage = "Incorrect format or check digit";

            #region TrackingNumber

            if (string.IsNullOrWhiteSpace(TrackingNumber))
                validationList.Add(InputValidation.Create($"trackingNumber", string.Empty, emptyMandatoryParameterMessage, emptyMandatoryParameterErrorCode));
            else if (TrackingNumber.Length > 64)
                validationList.Add(InputValidation.Create($"trackingNumber", TrackingNumber, invalidLenghtMessage, invalidLenghtErrorCode));
            else if (!TrackingNumber.All(c => char.IsLetterOrDigit(c) || c == '_' || c == '-' || c == '.' || c == ':'))
                validationList.Add(InputValidation.Create($"trackingNumber", TrackingNumber, invalidDigitMessage, invalidDigitErrorCode));

            #endregion

            #region SourceIban

            if (string.IsNullOrWhiteSpace(SourceIban))
                validationList.Add(InputValidation.Create($"sourceIban", "", emptyMandatoryParameterMessage, emptyMandatoryParameterErrorCode));
            else if (SourceIban.Length != 26)
                validationList.Add(InputValidation.Create($"sourceIban", SourceIban, invalidLenghtMessage, invalidLenghtErrorCode));
            else if (SourceIban.Substring(0, 2) != "IR")
                validationList.Add(InputValidation.Create($"sourceIban", SourceIban, "Iban format is invalid", invalidLenghtErrorCode));
            else if (!SourceIban.Remove(0, 2).All(char.IsDigit) || !SourceIban.ToLower().StartsWith("ir"))
                validationList.Add(InputValidation.Create($"sourceIban", SourceIban, invalidDigitMessage, invalidDigitErrorCode));
            #endregion

            #region DestinationIban

            if (string.IsNullOrWhiteSpace(DestinationIban))
                validationList.Add(InputValidation.Create($"destinationIban", DestinationIban, emptyMandatoryParameterMessage, emptyMandatoryParameterErrorCode));
            else if (DestinationIban.Length != 26)
                validationList.Add(InputValidation.Create($"destinationIban", DestinationIban, invalidLenghtMessage, invalidLenghtErrorCode));
            else if (DestinationIban.Substring(0, 2) != "IR")
                validationList.Add(InputValidation.Create($"destinationIban", DestinationIban, "Iban format is invalid", invalidLenghtErrorCode));
            else if (!DestinationIban.Remove(0, 2).All(char.IsDigit) || !DestinationIban.ToLower().StartsWith("ir"))
                validationList.Add(InputValidation.Create($"destinationIban", DestinationIban, invalidDigitMessage, invalidDigitErrorCode));

            #endregion

            #region ReferenceNumber

            if (!string.IsNullOrWhiteSpace(ReferenceNumber) && ReferenceNumber.Length > 35)
                validationList.Add(InputValidation.Create($"referenceNumber", ReferenceNumber, invalidLenghtMessage, invalidLenghtErrorCode));

            #endregion

            #region Amount

            if (string.IsNullOrWhiteSpace(Amount))
                validationList.Add(InputValidation.Create($"amount", Amount, emptyMandatoryParameterMessage, emptyMandatoryParameterErrorCode));
            else if (Amount.Length > 15 || long.Parse(Amount) < 1)
                validationList.Add(InputValidation.Create($"amount", Amount, "Invalid amount", invalidLenghtErrorCode));

            #endregion

            #region OwnerName

            if (string.IsNullOrWhiteSpace(OwnerName))
                validationList.Add(InputValidation.Create($"ownerName", OwnerName, emptyMandatoryParameterMessage, emptyMandatoryParameterErrorCode));
            else if (OwnerName.Length > 64)
                validationList.Add(InputValidation.Create($"ownerName", OwnerName, invalidLenghtMessage, invalidLenghtErrorCode));
            else if (OwnerName.Any(char.IsDigit))
                validationList.Add(InputValidation.Create($"ownerName", OwnerName, invalidDigitMessage, invalidDigitErrorCode));

            #endregion

            #region OwnerNationalId

            if (string.IsNullOrWhiteSpace(OwnerNationalId))
                validationList.Add(InputValidation.Create($"ownerNationalId", OwnerNationalId, emptyMandatoryParameterMessage, emptyMandatoryParameterErrorCode));
            else if (OwnerNationalId.Length > 16)
                validationList.Add(InputValidation.Create($"ownerNationalId", OwnerNationalId, invalidLenghtMessage, invalidLenghtErrorCode));
            else if (!OwnerNationalId.All(char.IsDigit))
                validationList.Add(InputValidation.Create($"ownerNationalId", OwnerNationalId, invalidDigitMessage, invalidDigitErrorCode));

            #endregion

            #region Description

            if (!string.IsNullOrWhiteSpace(Description) && Description.Length > 250)
                validationList.Add(InputValidation.Create($"description", Description, invalidLenghtMessage, invalidLenghtErrorCode));

            #endregion

            #region TransferType

            if (!string.IsNullOrWhiteSpace(TransferType) && (!int.TryParse(TransferType, out int intTransferType) || !Enum.IsDefined(typeof(TransferType), intTransferType)))
            {
                validationList.Add(InputValidation.Create($"transferType", TransferType, "Invalid TransferType", 5));
            }
            else if (TransferType != ((int)Shared.TransferType.ACH).ToString() && TransferType != ((int)Shared.TransferType.RTGS).ToString())
                validationList.Add(InputValidation.Create($"transferType", TransferType, "The requested transaction hasn't been implemented.", 6));

            #endregion

            #region Ibans

            try
            {
                if (!CheckExistIBAN(validationList, "sourceIban") && SourceIban.Substring(4, 3) != sourceBankId)
                {
                    validationList.Add(InputValidation.Create($"sourceIban", SourceIban, "The entered sourceIban does not belong to the source bank", 5));
                }
                //else
                //{
                //    try
                //    {
                //        if (!CheckExistIBAN(validationList, "destinationIban") && DestinationIban.Substring(4, 3) == sourceBankId)
                //        {
                //            validationList.Add(InputValidation.Create($"destinationIban", DestinationIban, "It is not possible to transfer from the source bank to the same destination bank.", 5));
                //        }
                //    }
                //    catch
                //    {
                //        if (!CheckExistIBAN(validationList, "destinationIban"))
                //            validationList.Add(InputValidation.Create($"destinationIban", DestinationIban, "Invalid destinationIban", 5));
                //    }
                //}
            }
            catch
            {
                if (!CheckExistIBAN(validationList, "sourceIban"))
                    validationList.Add(InputValidation.Create($"sourceIban", SourceIban, "Invalid sourceIban", 5));
            }

            #endregion

            #region TransactionDate

            try
            {
                DateTime? fromDate;
                if (!string.IsNullOrWhiteSpace(TransactionDate))                    
                    fromDate = TransactionDate.TimeStampToLocalTime();
            }
            catch
            {
                validationList.Add(InputValidation.Create(string.Empty, string.Empty, "Invalid TransactionDate field format", 0));
            }

            #endregion

            var errorList = new List<Error>();

            if (validationList != null && validationList.Any())
            {
                var errors = validationList.Select(x => Error.Set(x.ErrorCode, x.Message, x.ParamName + (string.IsNullOrWhiteSpace(x.ParamValue) ? string.Empty : " : " + x.ParamValue))).ToList();
                errorList.AddRange(errors);
            }
            return errorList;
        }

        public static bool CheckExistIBAN(List<InputValidation> validationList, string propertyName)
        {
            var isExistIBAN = validationList.Any(item => (item.ParamName + (string.IsNullOrWhiteSpace(item.ParamValue) ? string.Empty : " : " + item.ParamValue)).Contains(propertyName));
            return isExistIBAN;
        }
    }
}
