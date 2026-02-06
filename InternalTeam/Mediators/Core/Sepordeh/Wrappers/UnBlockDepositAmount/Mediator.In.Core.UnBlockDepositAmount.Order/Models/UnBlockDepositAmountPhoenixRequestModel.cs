using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.UnBlockDepositAmount.Order.Models
{
    internal class UnBlockDepositAmountPhoenixRequestModel
    {

        public string TransactionId { get; set; }
        public string Iban { get; set; }
        public string SwiftCode { get; set; }
        public string OrganizationCode { get; set; }
        public string TraceNumber { get; set; }
        public string UnBlockAmount { get; set; }
        public string Password { get; set; }
        public string LetterNumber { get; set; }
        public string LetterTitle { get; set; }
        public string LetterContext { get; set; }
        public string LetterCauseCode { get; set; }
        public string LetterDate { get; set; }
        public string LetterReceiptDate { get; set; }
        public string DeadlineDate { get; set; }
        public string LetterContextImage { get; set; }
        public string Port { get; set; } //= "Pure";
        public string LetterFileAddress { get; set; }

        public static string CreateRequestModel(InputRequestModel inputRequestModel, string iban)
        {
            return new UnBlockDepositAmountPhoenixRequestModel
            {
                TransactionId = inputRequestModel.TransactionId,
                LetterTitle = inputRequestModel.LetterTitle,
                Iban = iban,
                OrganizationCode = inputRequestModel.Organization.ToSafeString(),
                SwiftCode = inputRequestModel.SwiftCode,
                LetterNumber = inputRequestModel.LetterNumber,
                LetterContext = inputRequestModel.LetterContext,
                DeadlineDate = inputRequestModel.DeadlineDate,
                UnBlockAmount = inputRequestModel.CanceledBlockAmounts.ToSafeString(),
                LetterDate = inputRequestModel.LetterDate,
                LetterReceiptDate = inputRequestModel.LetterReceiptDate,
                LetterContextImage = inputRequestModel.ContextImage,
                LetterCauseCode = inputRequestModel.LetterCause,
                Password = inputRequestModel.Password,
                Port = string.IsNullOrEmpty(inputRequestModel.UnblockPort.ToSafeString()) ? "Pod" : inputRequestModel.UnblockPort.ToSafeString(),
                TraceNumber = inputRequestModel.TraceNumber,
                LetterFileAddress = inputRequestModel.LetterFileAddress
            }.ToSafeJson();
        }
    }
}