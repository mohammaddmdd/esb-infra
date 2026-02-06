using System;

namespace Mediator.Shaparak.PayaTransferRequest.End.Helpers
{
    public static class CommonHelper
    {
        public static long GetTotalMillisecondTransactionDate(DateTime transactionDate)
        {
            var sourceDate = new DateTime(1970, 1, 1);
            var span = transactionDate - sourceDate;
            var longTransactionDate = (long)span.TotalMilliseconds;
            return longTransactionDate;
        }        
    }
}
