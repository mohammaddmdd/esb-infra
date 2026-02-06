namespace Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Order.Models
{
    public class OutputRequestUnBlockCredit
    {
        public string TransactionId { get; set; }

        public string HashCode { get; set; }

        public decimal? Amount { get; set; }

        public string Description { get; set; }

        public string CustomSmsText { get; set; }

        public static OutputRequestUnBlockCredit Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
            {
                return null;
            }

            return new OutputRequestUnBlockCredit
            {
                TransactionId = inputRequest.TransactionId,
                Amount = inputRequest.UnBlockAmount,
                CustomSmsText = inputRequest.UnBlockCustomSmsText,
                Description = inputRequest.Description,
                HashCode = inputRequest.HashCode
            };
        }
    }
}
