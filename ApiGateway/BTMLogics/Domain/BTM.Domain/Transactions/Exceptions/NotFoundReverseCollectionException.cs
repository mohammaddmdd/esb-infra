namespace BTM.Domain.Transactions.Exceptions
{
    public class NotFoundReverseCollectionException : TransacionException
    {
        public NotFoundReverseCollectionException() : base(1108, "تراکنش یافت نشد") { }
    }
}
