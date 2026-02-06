namespace BTM.Domain.Transactions.Exceptions
{
    public class IrreversibleTransactionException : TransacionException
    {
        public IrreversibleTransactionException() : base(1767, "تراکنش غیر قابل بازگشت می باشد") { }
    }
}
