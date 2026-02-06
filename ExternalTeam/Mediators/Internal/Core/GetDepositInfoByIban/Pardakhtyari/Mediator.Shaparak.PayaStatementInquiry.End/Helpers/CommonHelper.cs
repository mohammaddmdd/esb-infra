using System;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Shaparak.PayaStatementInquiry.End.Helpers
{
    public static class CommonHelper
    {
        public static long GetTotalMillisecondDateTime(string date, string time)
        {
            DateTime sourceDate = new DateTime(1970, 1, 1);
            var splitedTime = time.Split('.');
            var realTime = splitedTime[0] + ":" + splitedTime[1];
            var gregorianDate = date.ToGregorianDate();
            var splitedDate = gregorianDate.Split('/');
            var realDate = splitedDate[0] + "/" + splitedDate[2] + "/" + splitedDate[1];
            DateTime.TryParse(realDate + " " + realTime, out DateTime ipgTransactionDate);
            TimeSpan span = ipgTransactionDate.ToUniversalTime() - sourceDate;
            var transactionDate = (long)span.TotalMilliseconds;
            return transactionDate;
        }
    }
}
