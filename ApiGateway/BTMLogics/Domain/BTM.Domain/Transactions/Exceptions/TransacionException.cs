using System;

namespace BTM.Domain.Transactions.Exceptions
{
    public abstract class TransacionException : Exception
    {
        protected TransacionException(int code, string message) : base(message)
        {
            Code = code;
        }

        public int Code { get; protected set; }
    }
}
