 
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;

namespace Mediator.In.Core.BlockDepositAmount.Order.Models
{
    public class OutputRequestModel
    {
        public static byte[] CreateDigitalRequestModel(InputRequestModel inputRequestModel, string iban)
        {
            return new DigitalInputRequestModel
            {
                TransactionId = inputRequestModel.TransactionId,
                Iban = iban,
                Organization = inputRequestModel.Organization,
                Currency = inputRequestModel.SwiftCode,
                Type = "BLOCKINFO_TYPE_FOR_PARTIAL_CUSTOMER_ACCOUNT",
                Amount = inputRequestModel.BlockAmounts,
                LetterTitle = inputRequestModel.LetterTitle,
                Number = inputRequestModel.LetterNumber,
                LetterDate = inputRequestModel.LetterDate,
                LetterDescription = inputRequestModel.LetterContext,
                BlockLetterCause = inputRequestModel.LetterCause,
                LetterFileAddress = inputRequestModel.LetterFileAddress,
                DueDate = inputRequestModel.DueDate,
                Port = string.IsNullOrEmpty(inputRequestModel.BlockPort.ToSafeString()) ? "" : inputRequestModel.BlockPort.ToSafeString(),
                TrackingCode = inputRequestModel.TrackingCode
            }.ToJson().ConvertToBytes();
        }

        public static string CreatePhoenixRequestModel(InputRequestModel inputRequestModel, string iban)
        {
            return new PhoenixInputRequestModel
            {
                TransactionId = inputRequestModel.TransactionId,
                LetterTitle = inputRequestModel.LetterTitle,
                Iban = iban,
                SwiftCode = inputRequestModel.SwiftCode,
                LetterNumber = inputRequestModel.LetterNumber,
                HasInterest = true,
                LetterDeadline = inputRequestModel.DeadlineDate,
                LetterContext = inputRequestModel.LetterContext,
                BlockAmount = inputRequestModel.BlockAmounts.ToSafeString(),
                LetterDate = inputRequestModel.LetterDate,
                LetterReceiptDate = inputRequestModel.LetterReceiptDate,
                LetterCauseCode = inputRequestModel.LetterCause,
                Password = inputRequestModel.Password,
                OrganizationCode = inputRequestModel.Organization.ToSafeString(),
                Port = inputRequestModel.BlockPort.ToSafeString(),
               
            }.ToJson();
        }
    }
}
