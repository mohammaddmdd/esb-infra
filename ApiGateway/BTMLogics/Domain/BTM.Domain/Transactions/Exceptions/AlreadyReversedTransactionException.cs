using SharedLibrary_Temp;
using System;
using System.Collections.Generic;

namespace BTM.Domain.Transactions.Exceptions
{
    public class AlreadyReversedTransactionException : Exception
    {
        public IEnumerable<object> ReversedData { get; private set; }

        public AlreadyReversedTransactionException(string reversedObject)
        {
            ReversedData = reversedObject.JsonDeserialize<IEnumerable<object>>();
        }

        public AlreadyReversedTransactionException(IEnumerable<object> reversedObject)
        {
            ReversedData = reversedObject;
        }

    }
}
