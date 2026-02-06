using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.BlockDepositAmountPhoenix.Start.Models
{
    public class DigitalRequestModel
    {
        public string Iban { get; set; }

        public int? Organization { get; set; }

        public string Currency { get; set; }

        public string Type { get; set; }

        public string TransactionId { get; set; }

        public string LetterTitle { get; set; }

        public string Number { get; set; }

        public string LetterDate { get; set; }

        public string LetterDescription { get; set; }

        public string BlockLetterCause { get; set; }

        public string LetterFileAddress { get; set; }

        public string DueDate { get; set; }

        public string Port { get; set; }
        public decimal? Amount { get; set; }
        public string BlockLetterNumber { get; set; }


        public static DigitalRequestModel CreateRequest(InputRequestModel inputRequestModel)
        {
            var iban = inputRequestModel.Iban.ToLower().Contains("ir") ? inputRequestModel.Iban.ToLower().Replace("ir", "") : inputRequestModel.Iban;

            return new DigitalRequestModel
            {
                TransactionId = inputRequestModel.TransactionId,
                Iban = iban,
                Organization = inputRequestModel.OrganizationCode.ToSafeInt(),
                Currency = inputRequestModel.SwiftCode,
                Type = "BLOCKINFO_TYPE_FOR_PARTIAL_CUSTOMER_ACCOUNT",
                Amount = inputRequestModel.BlockAmount.ToSafeDecimal(),
                LetterTitle = inputRequestModel.LetterTitle,
                Number = inputRequestModel.LetterNumber,
                LetterDate = inputRequestModel.LetterDate,
                LetterDescription = inputRequestModel.LetterContext,
                BlockLetterCause = inputRequestModel.LetterCauseCode,
                LetterFileAddress = inputRequestModel.LetterFileAddress,
                DueDate = inputRequestModel.DueDate,
                Port = string.IsNullOrEmpty(inputRequestModel.Port) ? "Pod" : inputRequestModel.Port,
                BlockLetterNumber = inputRequestModel.LetterNumber,
            };
        }
    }

}
