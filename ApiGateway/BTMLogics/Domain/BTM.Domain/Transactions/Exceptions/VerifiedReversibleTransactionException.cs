namespace BTM.Domain.Transactions.Exceptions
{
    public class VerifiedReversibleTransactionException : TransacionException
    {
        public VerifiedReversibleTransactionException() : base(1982, "تراکنش تایید شده غیر قابل بازگشت می باشد") { }
    }
}
