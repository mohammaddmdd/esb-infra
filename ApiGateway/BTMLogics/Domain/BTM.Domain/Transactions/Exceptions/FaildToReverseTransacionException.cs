namespace BTM.Domain.Transactions.Exceptions
{
    public class FaildToReverseTransacionException : TransacionException
    {
        private const string failedMessage = "درخواست بازگشت تراکنش ناموفق بود";

        public FaildToReverseTransacionException() : base(1981, failedMessage) { }
        public FaildToReverseTransacionException(int code, string message)
            : base(code, string.IsNullOrWhiteSpace(message) ? failedMessage : message) { }
    }
}
