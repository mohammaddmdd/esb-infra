
using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ExceptionHelper = Mediator.Pol.PolDebtorTransactionReport.Helpers.ExceptionHelper;

namespace Mediator.Pol.PolDebtorTransactionReport.Models
{
    public class InputRequest
    {
        public string ReferenceNumber { get; set; }

        public string TransactionIdentification { get; set; }

        public string CustomerNumber { get; set; }

        public string DepositNumber { get; set; }

        public string IBAN { get; set; }

        public string DestIBAN { get; set; }

        public string DateFrom { get; set; }

        public string DateTo { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Range(1::)=>1685")]
        public double? AmountFrom { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Range(1::)=>1685")]
        public double? AmountTo { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Range(1::)=>1194")]
        public int? NumberOfTransactions { get; set; }

        public int? TerminalType { get; set; }

        public string PaymentOrderIdentity { get;set; }

        internal void ValidateRequest(int maxReportRowCount)
        {
            if (string.IsNullOrEmpty(ReferenceNumber) && string.IsNullOrEmpty(TransactionIdentification) && string.IsNullOrEmpty(PaymentOrderIdentity) && string.IsNullOrEmpty(CustomerNumber) && string.IsNullOrEmpty(DepositNumber) && string.IsNullOrEmpty(IBAN))
                throw new MediatorException("InvalidRequest", 2947, ExceptionHelper.GenerateErrors(3097, new List<string> { "ReferenceNumber", "TransactionIdentification", "PaymentOrderIdentity", "CustomerNumber", "DepositNumber", "IBAN" }));

            PersianDateTimeHelper startDate = null;
            PersianDateTimeHelper endDate = null;
            bool isValidStartDate = false;
            bool isValidEndDate = false;
            var errorList = new List<ErrorItemWithValue>();

            if (string.IsNullOrEmpty(ReferenceNumber) && string.IsNullOrEmpty(TransactionIdentification) && string.IsNullOrEmpty(PaymentOrderIdentity))
            {
                if ((string.IsNullOrWhiteSpace(DateFrom) || string.IsNullOrWhiteSpace(DateTo)) && NumberOfTransactions == null)
                {
                    if (string.IsNullOrWhiteSpace(DateFrom))
                        errorList.Add(ExceptionHelper.GenerateError(3097, "DateFrom"));

                    if (string.IsNullOrWhiteSpace(DateTo))
                        errorList.Add(ExceptionHelper.GenerateError(3097, "DateTo"));

                    if (NumberOfTransactions == null)
                        errorList.Add(ExceptionHelper.GenerateError(3097, "NumberOfTransactions"));
                }
                if (errorList.Any())
                    throw new MediatorException("InvalidRequest", 2947, errorList);
            }

            if (!string.IsNullOrWhiteSpace(DateFrom))
            {
                isValidStartDate = PersianDateTimeHelper.TryParse(Regex.Replace(DateFrom, @"[^\d]", string.Empty).PadRight(17, '0'), out startDate);
                if (!isValidStartDate)
                    errorList.Add(ExceptionHelper.GenerateError(1130, "DateFrom", DateFrom));

                if (isValidStartDate && startDate.ToString("yyyy/MM/dd-HH:mm:ss") != DateFrom)
                    errorList.Add(ExceptionHelper.GenerateError(1207, "DateFrom", DateFrom));
            }

            if (!string.IsNullOrWhiteSpace(DateTo))
            {
                isValidEndDate = PersianDateTimeHelper.TryParse(Regex.Replace(DateTo, @"[^\d]", string.Empty).PadRight(17, '0'), out endDate);
                if (!isValidEndDate)
                    errorList.Add(ExceptionHelper.GenerateError(1131, "DateTo", DateTo));

                if (isValidEndDate && endDate.ToString("yyyy/MM/dd-HH:mm:ss") != DateTo)
                    errorList.Add(ExceptionHelper.GenerateError(1207, "DateTo", DateTo));
            }

            if (isValidStartDate && isValidEndDate && startDate > endDate)
                errorList.Add(ExceptionHelper.GenerateError(1130, "DateFrom", startDate));

            if (AmountFrom != null && AmountTo != null && AmountFrom > AmountTo)
                errorList.Add(ExceptionHelper.GenerateError(1107, "AmountFrom", AmountFrom));

            if (NumberOfTransactions != null && NumberOfTransactions > maxReportRowCount)
                errorList.Add(ExceptionHelper.GenerateError(15, "NumberOfTransactions", NumberOfTransactions));

            if (errorList.Any())
                throw new MediatorException("InvalidRequest", 1038, errorList);
        }
    }
}
