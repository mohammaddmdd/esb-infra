using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using SharedLibrary_Temp;
using System;

namespace Mediator.In.Core.FullBlockDeposit.Start.Models
{
    public class DigitalRequestModel
    {
        //public string TransactionId { get; set; }
        public string Iban { get; set; }
        public int? Organization { get; set; }
        public string UserId { get; set; }
        public string Wallet { get; set; }
        public string Currency { get; set; }
        public string Type { get; set; }
        public string TransactionId { get; set; }
        public decimal? Amount { get; set; }
        public string LetterTitle { get; set; }
        public string Number { get; set; }
        public string LetterDate { get; set; }
        public string LetterDescription { get; set; }
        public string BlockLetterCause { get; set; }
        public string LetterFileAddress { get; set; }
        public string SendSms { get; set; }
        public string DueDate { get; set; }
        public string Port { get; set; }
        public long? TrackingCode { get; set; }

        public static DigitalRequestModel CreateRequestModel(InputRequestModel inputRequest)
        {
            var iban = inputRequest.Iban.ToLower().Contains("ir") ? inputRequest.Iban.ToLower().Replace("ir", "") : inputRequest.Iban;
            return new DigitalRequestModel
            {
                TransactionId = inputRequest.TransactionId,
                Iban = iban,
                Organization = inputRequest.OrganizationCode.ToSafeInt(),
                Currency = inputRequest.SwiftCode,
                Type = "BLOCKINFO_TYPE_FOR_COMPLETE_CUSTOMER_ACCOUNT",
                LetterTitle = inputRequest.LetterTitle,
                Number = inputRequest.LetterNumber,
                LetterDate = inputRequest.LetterDate,
                LetterDescription = inputRequest.LetterContext,
                BlockLetterCause = inputRequest.LetterCauseCode,
                DueDate = inputRequest.LetterDeadline,
                Port = inputRequest.BlockPort.ToString()
            };
        }
    }
}