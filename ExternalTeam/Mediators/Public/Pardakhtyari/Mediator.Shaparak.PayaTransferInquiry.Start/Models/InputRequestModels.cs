using System;
using System.Linq;
using System.Collections.Generic;
using Mediator.Shaparak.PayaTransferInquiry.Start.Shared;
using Mediator.Shaparak.PayaTransferInquiry.Start.Helpers;
using Mediator.Shaparak.PayaTransferInquiry.Start.Extensions;
using Mediator.Shaparak.PayaTransferInquiry.Start.Shared.Enums;
using Mediator.Shaparak.PayaTransferInquiry.Start.Models.SubModels;

namespace Mediator.Shaparak.PayaTransferInquiry.Start.Models
{
    public class InputRequest
    {
        public List<string> SourceIbans { get; set; } = new List<string>();
        public string TransferType { get; set; }
        public string FromTransferDate { get; set; }
        public string ToTransferDate { get; set; }
        public string FromRegistrationDate { get; set; }
        public string ToRegistrationDate { get; set; }
        public List<string> TrackingNumbers { get; set; } = new List<string>();
        public List<string> TransactionIds { get; set; } = new List<string>();
        public List<string> ReferenceNumbers { get; set; } = new List<string>();
        public string FromAmount { get; set; }
        public string ToAmount { get; set; }
        public List<string> DestinationIbans { get; set; } = new List<string>();
        public string Status { get; set; }

        #region VALIDATE INPUT REQ

        internal List<ErrorResult> Validate(int maxCount)
        {
            var errors = new List<ErrorResult>();
            if (SourceIbans?.Count > maxCount)
            {
                var error = ErrorResult.Create((int)ShaparakErrorCode.PublicError, "Data outside the acceptable range.", nameof(SourceIbans));
                errors.Add(error);
            }
            if (ReferenceNumbers?.Count > maxCount)
            {
                var error = ErrorResult.Create((int)ShaparakErrorCode.PublicError, "Data outside the acceptable range.", nameof(ReferenceNumbers));
                errors.Add(error);
            }
            if (TrackingNumbers?.Count > maxCount)
            {
                var error = ErrorResult.Create((int)ShaparakErrorCode.PublicError, "Data outside the acceptable range.", nameof(TrackingNumbers));
                errors.Add(error);
            }
            if (TransactionIds?.Count > maxCount)
            {
                var error = ErrorResult.Create((int)ShaparakErrorCode.PublicError, "Data outside the acceptable range.", nameof(TransactionIds));
                errors.Add(error);
            }

            if (!string.IsNullOrWhiteSpace(TransferType) && (!int.TryParse(TransferType, out int intTransferType) || !Enum.IsDefined(typeof(TransferType), intTransferType)))
            {
                var error = ErrorResult.Create((int)ShaparakErrorCode.DataMismatch, "Invalid TransferType", nameof(TransferType));
                errors.Add(error);
            }

            if (!string.IsNullOrWhiteSpace(Status) && (!int.TryParse(Status, out int intStatus) || !Enum.IsDefined(typeof(StatusType), intStatus)))
            {
                var error = ErrorResult.Create((int)ShaparakErrorCode.PublicError, "Invalid Status", nameof(Status));
                errors.Add(error);
            }

            return errors;
        }

        internal (bool arrayObjectsFilled, bool useBTM) CheckArrayObjectsFilled()
        {
            var isSourceIbansFill = SourceIbans != null && SourceIbans.Any(x => !string.IsNullOrWhiteSpace(x));
            var isTrxFill = TransactionIds != null && TransactionIds.Any(x => !string.IsNullOrWhiteSpace(x));
            var isTrackFill = TrackingNumbers != null && TrackingNumbers.Any(x => !string.IsNullOrWhiteSpace(x));
            var isRefFill = ReferenceNumbers != null && ReferenceNumbers.Any(x => !string.IsNullOrWhiteSpace(x));

            var useBTM = isTrxFill || isTrackFill || isRefFill;
            var arrayObjectsFilled = isSourceIbansFill || useBTM;
            return (arrayObjectsFilled, useBTM);
        }

        public void ValidateInputParamesRange(List<ErrorResult> errorList)
        {
            var validationList = new List<(string paramName, string paramValue, string message, int errorCode)>();

            var invalidDigitMessage = "Incorrect format or check digit";
            var invalidLenghtMessage = "Invalid input data lenght";

            DateTime? fromTransactionDate = null;
            DateTime? toTransactionDate = null;
            DateTime? fromRegistrationDate = null;
            DateTime? toRegistrationDate = null;

            #region Date

            try
            {
                DateTime? fromDate = null, toDate = null;
                if (!string.IsNullOrWhiteSpace(FromTransferDate))
                {
                    fromDate = FromTransferDate.TimeStampToLocalTime();
                    fromTransactionDate = FromTransferDate.ToMiliSecond();
                }

                if (!string.IsNullOrWhiteSpace(ToTransferDate))
                {
                    toDate = ToTransferDate.TimeStampToLocalTime();
                    toTransactionDate = ToTransferDate.ToMiliSecond();
                }

                if (!string.IsNullOrWhiteSpace(FromTransferDate) && !string.IsNullOrWhiteSpace(ToTransferDate))
                    if ((toDate?.Date - fromDate?.Date)?.Days > 31)
                        validationList.Add((nameof(FromTransferDate), FromTransferDate, "The date interval can't be longer than one month", 1));
            }
            catch
            {
                validationList.Add((string.Empty, string.Empty, "Invalid TransferDate field format", 0));
            }

            try
            {
                DateTime? fromDate = null, toDate = null;
                if (!string.IsNullOrWhiteSpace(FromRegistrationDate))
                {
                    fromDate = FromRegistrationDate.TimeStampToLocalTime();
                    fromRegistrationDate = FromRegistrationDate.ToMiliSecond();
                }

                if (!string.IsNullOrWhiteSpace(ToRegistrationDate))
                {
                    toDate = ToRegistrationDate.TimeStampToLocalTime();
                    toRegistrationDate = ToRegistrationDate.ToMiliSecond();
                }

                if (!string.IsNullOrWhiteSpace(FromRegistrationDate) && !string.IsNullOrWhiteSpace(ToRegistrationDate))
                    if ((toDate?.Date - fromDate?.Date)?.Days > 31)
                        validationList.Add((nameof(FromRegistrationDate), FromRegistrationDate, "The date interval can't be longer than one month", 1));
            }
            catch
            {
                validationList.Add((string.Empty, string.Empty, "Invalid RegistrationDate field format", 0));
            }                           

            if (fromTransactionDate != null && toTransactionDate != null && (fromTransactionDate > toTransactionDate))
            {
                validationList.Add((nameof(FromTransferDate), FromTransferDate, "FromTransferDate can't be greater than ToTransferDate", (int)ShaparakErrorCode.NotDataForRequiredField));
            }

            if (fromRegistrationDate != null && toRegistrationDate != null && fromRegistrationDate > toRegistrationDate)
            {
                validationList.Add((nameof(FromRegistrationDate), FromRegistrationDate, "FromRegistrationDate can't be greater than ToRegistrationDate", (int)ShaparakErrorCode.NotDataForRequiredField));
            }

            #endregion

            #region TrackingNumbers

            if (TrackingNumbers != null && TrackingNumbers.Any())
            {
                for (int i = 0; i < TrackingNumbers.Count; i++)
                {

                    if (!string.IsNullOrWhiteSpace(TrackingNumbers[i]) && !TrackingNumbers[i].All(c => char.IsLetterOrDigit(c) || c == '_' || c == '-' || c == '.' || c == ':'))
                    {
                        var validation = ($"{nameof(TrackingNumbers)}[{i}]", TrackingNumbers[i], invalidDigitMessage, (int)ShaparakErrorCode.InvalidDigit);
                        validationList.Add(validation);
                    }
                    else if (!string.IsNullOrWhiteSpace(TrackingNumbers[i]) && TrackingNumbers[i].Length > 64)
                    {
                        var validation = ($"{nameof(TrackingNumbers)}[{i}]", TrackingNumbers[i], invalidLenghtMessage, (int)ShaparakErrorCode.DataMismatch);
                        validationList.Add(validation);
                    }

                }
            }

            #endregion

            #region SourceIbans

            if (SourceIbans != null && SourceIbans.Any())
            {
                for (int i = 0; i < SourceIbans.Count; i++)
                {
                    if (!string.IsNullOrWhiteSpace(SourceIbans[i]) && SourceIbans[i].Length != 26)
                        validationList.Add(($"{nameof(SourceIbans)}[{i}]", SourceIbans[i], invalidLenghtMessage, (int)ShaparakErrorCode.DataMismatch));

                    else if (!string.IsNullOrWhiteSpace(SourceIbans[i]) && (!SourceIbans[i].Remove(0, 2).All(char.IsDigit) || SourceIbans[i].Substring(0, 2) != "IR" || !SourceIbans[i].StartsWith("IR")))
                        validationList.Add(($"{nameof(SourceIbans)}[{i}]", SourceIbans[i], invalidDigitMessage, (int)ShaparakErrorCode.InvalidDigit));
                }
            }

            #endregion

            #region DestinationIbans

            if (DestinationIbans != null && DestinationIbans.Any())
            {
                for (int i = 0; i < DestinationIbans.Count; i++)
                {
                    if (!string.IsNullOrWhiteSpace(DestinationIbans[i]) && DestinationIbans[i].Length != 26)
                        validationList.Add(($"{nameof(DestinationIbans)}[{i}]", DestinationIbans[i], invalidLenghtMessage, (int)ShaparakErrorCode.DataMismatch));

                    else if (!string.IsNullOrWhiteSpace(DestinationIbans[i]) && (!DestinationIbans[i].Remove(0, 2).All(char.IsDigit) || DestinationIbans[i].Substring(0, 2) != "IR" || !DestinationIbans[i].StartsWith(MediatorConst.IR)))
                        validationList.Add(($"{nameof(DestinationIbans)}[{i}]", DestinationIbans[i], invalidDigitMessage, (int)ShaparakErrorCode.InvalidDigit));
                }
            }

            #endregion

            #region TransactionIds

            if (TransactionIds != null && TransactionIds.Any())
            {
                for (int i = 0; i < TransactionIds.Count; i++)
                {
                    if (!string.IsNullOrWhiteSpace(TransactionIds[i]) && !TransactionIds[i].All(char.IsDigit))
                        validationList.Add(($"{nameof(TransactionIds)}[{i}]", TransactionIds[i], invalidDigitMessage, (int)ShaparakErrorCode.InvalidDigit));
                }
            }

            #endregion

            #region ReferenceNumbers

            if (ReferenceNumbers != null && ReferenceNumbers.Any())
            {
                for (int i = 0; i < ReferenceNumbers.Count; i++)
                {
                    if (!string.IsNullOrWhiteSpace(ReferenceNumbers[i]) && ReferenceNumbers[i].Length > 35)
                        validationList.Add(($"{nameof(ReferenceNumbers)}[{i}]", ReferenceNumbers[i], invalidLenghtMessage, (int)ShaparakErrorCode.DataMismatch));
                }
            }

            #endregion

            if (!string.IsNullOrWhiteSpace(FromAmount) && (FromAmount.Length > 15 || long.Parse(FromAmount) < 0))
                validationList.Add((nameof(FromAmount), FromAmount, invalidLenghtMessage, (int)ShaparakErrorCode.DataMismatch));

            if (!string.IsNullOrWhiteSpace(ToAmount) && (ToAmount.Length > 15 || long.Parse(ToAmount) < 0))
                validationList.Add((nameof(ToAmount), ToAmount, invalidLenghtMessage, (int)ShaparakErrorCode.DataMismatch));

            if (validationList.Any())
            {
                var errors = validationList.Select(x => ErrorResult.Create(x.errorCode, x.message, x.paramName + (string.IsNullOrWhiteSpace(x.paramValue) ? string.Empty : " : " + x.paramValue))).ToList();
                errorList.AddRange(errors);
            }
        }

        #endregion
    }
}
