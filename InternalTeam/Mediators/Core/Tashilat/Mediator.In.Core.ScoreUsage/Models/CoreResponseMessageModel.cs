
namespace Mediator.In.Core.ScoreUsage.Models
{
    internal class CoreResponseMessage
    {
        public string RsCode { get; set; }

        public string ErrorMessage { get; set; }

        public string TransactionCode { get; set; }

        public static CoreResponseMessage Create(string rsCode, string errorMessage, string transactionCode)
        {
            return new CoreResponseMessage()
            {
                ErrorMessage = errorMessage,
                RsCode = rsCode,
                TransactionCode = transactionCode
            };
        }
    }
}