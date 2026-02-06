using System.Linq;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Shaparak.PayaStatementInquiry.Start.Helpers;
using Mediator.Shaparak.PayaStatementInquiry.Start.Models.SubModels;

namespace Mediator.Shaparak.PayaStatementInquiry.Start.Models
{
    public class InputRequest
    {
        public string Iban { get; set; }

        public string FromDate { get; set; }

        public string ToDate { get; set; }

        public string TurnoverType { get; set; }

        public string FromAmount { get; set; }

        public string ToAmount { get; set; }

        public string VoucherDescription { get; set; }

        public string ArticleDescription { get; set; }

        public List<string> ReferenceNumbers { get; set; }

        public string Offset { get; set; }

        public string PageSize { get; set; }

        public void Validate(List<Error> errorList)
        {
            var validationList = new List<(string paramName, string paramValue, string message, int errorCode)>();

            var invalidLenghtErrorCode = 5;
            var invalidLenghtMessage = "Invalid input data lenght";

            var invalidDigitErrorCode = 2;
            var invalidDigitMessage = "Incorrect format or check digit";

            var mandatoryErrorCode = 1;
            var mandatoryErrorMessage = "The required parameter cannot be null";

            #region Date

            try
            {
                if (string.IsNullOrWhiteSpace(FromDate) || string.IsNullOrWhiteSpace(ToDate))
                {
                    if (string.IsNullOrWhiteSpace(FromDate))
                        validationList.Add(("fromDate", FromDate, mandatoryErrorMessage, mandatoryErrorCode));
                    if (string.IsNullOrWhiteSpace(ToDate))
                        validationList.Add(("ToDate", ToDate, mandatoryErrorMessage, mandatoryErrorCode));
                }
                else
                {
                    var fromDate = FromDate.TimeStampToLocalTime();
                    var toDate = ToDate.TimeStampToLocalTime();

                    if (fromDate > toDate)
                        validationList.Add(("fromDate", FromDate, "FromDate can't be greater than ToDate", 1));
                    else if ((toDate.Date - fromDate.Date).Days > 31)
                        validationList.Add(("fromDate", FromDate, "The date interval can't be longer than one month", 1));
                }
            }
            catch
            {
                validationList.Add((string.Empty, string.Empty, "Invalid Date field format", 0));
            }

            #endregion

            #region Iban

            if (string.IsNullOrWhiteSpace(Iban))
                validationList.Add(("iban", Iban, mandatoryErrorMessage, mandatoryErrorCode));
            else if (Iban.Length != 26)
                validationList.Add(("iban", Iban, invalidLenghtMessage, invalidLenghtErrorCode));
            else if (!Iban.Remove(0, 2).All(char.IsDigit) || !Iban.StartsWith("IR"))
                validationList.Add(("iban", Iban, invalidDigitMessage, invalidDigitErrorCode));

            #endregion

            #region Offset

            if (string.IsNullOrWhiteSpace(Offset))
                validationList.Add(("offset", Offset, mandatoryErrorMessage, mandatoryErrorCode));
            else if (Offset.Length > 6)
                validationList.Add(("offset", Offset, invalidLenghtMessage, invalidLenghtErrorCode));
            else if (Offset.ToSafeLong() < 1)
                validationList.Add(("offset", Offset.ToString(), "Invalid offset", invalidLenghtErrorCode));

            #endregion

            #region PageSize

            if (string.IsNullOrWhiteSpace(PageSize))
                validationList.Add(("pageSize", PageSize, mandatoryErrorMessage, mandatoryErrorCode));
            else if (PageSize.Length > 4)
                validationList.Add(("pageSize", PageSize, invalidLenghtMessage, invalidLenghtErrorCode));
            else if (!int.TryParse(PageSize, out int intPageSize) || intPageSize < 1 || intPageSize > 1000)
                validationList.Add(("pageSize", PageSize.ToString(), "Invalid pageSize", invalidLenghtErrorCode));

            #endregion

            #region Amount

            if (!string.IsNullOrWhiteSpace(FromAmount) && (FromAmount.Length > 15 || !long.TryParse(FromAmount, out long longFromAmount) || longFromAmount < 0))
                validationList.Add(("fromAmount", FromAmount, invalidLenghtMessage, invalidLenghtErrorCode));

            if (!string.IsNullOrWhiteSpace(ToAmount) && (ToAmount.Length > 15 || !long.TryParse(ToAmount, out long longToAmount) || longToAmount < 0))
                validationList.Add(("toAmount", ToAmount, invalidLenghtMessage, invalidLenghtErrorCode));

            #endregion

            #region Other

            if (!string.IsNullOrWhiteSpace(ArticleDescription) && ArticleDescription.Length > 256)
                validationList.Add(("articleDescription", ArticleDescription, invalidLenghtMessage, invalidLenghtErrorCode));

            if (!string.IsNullOrWhiteSpace(VoucherDescription) && VoucherDescription.Length > 256)
                validationList.Add(("voucherDescription", VoucherDescription, invalidLenghtMessage, invalidLenghtErrorCode));

            if (ReferenceNumbers != null && ReferenceNumbers.Any())
                foreach (var referenceNumber in ReferenceNumbers)
                    if (!string.IsNullOrWhiteSpace(referenceNumber))
                        if (referenceNumber.Length > 35)
                            validationList.Add(("referenceNumbers", referenceNumber, invalidLenghtMessage, invalidLenghtErrorCode));

            #endregion

            if (validationList != null && validationList.Any())
                errorList.AddRange(validationList.Select(x => Error.Set(x.errorCode, x.message, x.paramName + (string.IsNullOrWhiteSpace(x.paramValue) ? string.Empty : " : " + x.paramValue))).ToList());
        }
    }
}
