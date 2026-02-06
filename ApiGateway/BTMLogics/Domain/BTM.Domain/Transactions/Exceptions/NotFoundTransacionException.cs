namespace BTM.Domain.Transactions.Exceptions
{
    public class NotFoundTransacionException : TransacionException
    {
        public NotFoundTransacionException() : base(1108, "تراکنش یافت نشد") { }
    }
}
