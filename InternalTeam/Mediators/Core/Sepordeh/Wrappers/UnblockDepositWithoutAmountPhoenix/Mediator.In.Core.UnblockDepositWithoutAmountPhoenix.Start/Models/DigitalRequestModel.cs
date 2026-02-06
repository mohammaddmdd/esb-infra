using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;

namespace Mediator.In.Core.UnblockDepositWithoutAmountPhoenix.Start.Models
{
    public class DigitalRequestModel
    {
        public int? Organization { get; set; }
        public string LetterNumber { get; set; }
        public string Iban { get; set; }
        public string BlockLetterNumber { get; set; }
        public string BlockId { get; set; }
        public string LetterTitle { get; set; }
        public string LetterDate { get; set; }
        public string LetterDescription { get; set; }
        public string LetterCause { get; set; }
        public string LetterFileAddress { get; set; }
        public string TransactionId { get; set; }
        public int? UnblockOrganization { get; set; }
        public string Port { get; set; }
        public long? TrackingCode { get; set; }

        public static string CreateRequestModel(InputRequestModel inputRequestModel)
        {
            var iban = inputRequestModel.Iban.ToLower().Contains("ir") ? inputRequestModel.Iban.ToLower().Replace("ir", "") : inputRequestModel.Iban;

            return new DigitalRequestModel
            {
                TransactionId = inputRequestModel.TransactionId,
                Iban = iban,
                Organization = inputRequestModel.OrganizationCode.ToSafeInt(),
                BlockId = inputRequestModel.TraceNumber,
                LetterTitle = inputRequestModel.LetterTitle,
                LetterNumber = inputRequestModel.LetterNumber,
                LetterDate = inputRequestModel.LetterDate,
                LetterDescription = inputRequestModel.LetterContext,
                LetterCause = inputRequestModel.LetterCauseCode,
                Port = string.IsNullOrEmpty(inputRequestModel.Port.ToSafeString()) ? "Pod" : inputRequestModel.Port.ToSafeString(),
                LetterFileAddress = inputRequestModel.LetterFileAddress,
                BlockLetterNumber = inputRequestModel.LetterNumber,
            }.ToSafeJson();
        }
    }
}
