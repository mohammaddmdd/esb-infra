using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.UnBlockDepositAmount.Order.Models
{
    public class DigitalRequestModel
    {

        public int? Organization { get; set; }
        public string LetterNumber { get; set; }
        public string Iban { get; set; }
        public string BlockLetterNumber { get; set; }
        public string LetterTitle { get; set; }
        public string LetterDate { get; set; }
        public string LetterDescription { get; set; }
        public string LetterCause { get; set; }
        public string TransactionId { get; set; }
        public string Port { get; set; }
        public long? TrackingCode { get; set; }
        public string DueDate { get; set; }





        public static string CreateRequestModel(InputRequestModel inputRequestModel, string iban)
        {
            iban = iban.ToLower().Contains("ir") ? iban.ToLower().Replace("ir", "") : iban;

            return new DigitalRequestModel
            {
                TransactionId = inputRequestModel.TransactionId,
                Iban = iban,
                Organization = inputRequestModel.Organization,
                LetterTitle = inputRequestModel.LetterTitle,
                LetterNumber = inputRequestModel.LetterNumber,
                BlockLetterNumber = inputRequestModel.BlockLetterNumber,
                LetterDate = inputRequestModel.LetterDate,
                LetterDescription = inputRequestModel.LetterContext,
                LetterCause = inputRequestModel.LetterCause,
                Port = string.IsNullOrEmpty(inputRequestModel.UnblockPort.ToSafeString()) ? "" : inputRequestModel.UnblockPort.ToSafeString(),
                TrackingCode = inputRequestModel.TrackingCode,
                DueDate = inputRequestModel.DueDate,
            }.ToSafeJson();
        }
    }
}
