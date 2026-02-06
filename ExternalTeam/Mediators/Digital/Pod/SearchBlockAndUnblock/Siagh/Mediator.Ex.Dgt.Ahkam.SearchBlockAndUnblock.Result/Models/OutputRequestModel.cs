using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Dgt.Ahkam.SearchBlockAndUnblock.Block.Result.Models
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

        internal static OutputRequest Create(InputRequest inputRequest, PodAccountBlockUnblock podAccountBlock, string transactionId)
        {
            if (inputRequest == null) return null;

            return new OutputRequest
            {
                Organization = inputRequest.Organization,
                Number = inputRequest.LetterNumber,
                LetterNumber = inputRequest.LetterNumber,
                Iban = inputRequest.AccountNumber,
                Amount = inputRequest.BlockAmount,
                DueDate = inputRequest.DueDate,
                UnblockOrganization = inputRequest.Organization.ToSafeInt(),
                BlockLetterNumber = inputRequest.BlockLetterNumber,
                LetterDescription = inputRequest.Description,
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
