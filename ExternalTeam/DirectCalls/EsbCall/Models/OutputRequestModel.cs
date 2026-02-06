using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace SiaghEsbCall.Models
{
    public class OutputRequest
    {
        public string Iban { get; set; }

        public string Organization { get; set; }

        public string Currency { get; set; }

        public string TransactionId { get; set; }

        public decimal? Amount { get; set; }

        public string LetterTitle { get; set; }

        public string Number { get; set; }

        public string LetterNumber { get; set; }

        public string LetterDate { get; set; }

        public string LetterDescription { get; set; }

        public string BlockLetterCause { get; set; }

        public string LetterCause { get; set; }

        public string DueDate { get; set; }

        public string Port { get; set; }

        public string BlockLetterNumber { get; set; }

        public int UnblockOrganization { get; set; }

        internal static OutputRequest Create(string organization, string iban, string letterNumber, string blockLetterNumber, decimal? blockAmount, PodAccountBlockUnblock podAccountBlock, string transactionId)
        {
            return new OutputRequest
            {
                Organization = organization,
                Number = letterNumber,
                LetterNumber = letterNumber,
                Iban = iban,
                Amount = blockAmount,                
                UnblockOrganization = organization.ToSafeInt(),
                BlockLetterNumber = blockLetterNumber,
                TransactionId = transactionId,
                Port = podAccountBlock.Port.ToString(),
                Currency = podAccountBlock.Currency,
                LetterTitle = podAccountBlock.LetterTitle,
                LetterDate = podAccountBlock.LetterDate,
                BlockLetterCause = podAccountBlock.BlockLetterCause,
                LetterCause = podAccountBlock.LetterCause,
            };
        }
    }
}
