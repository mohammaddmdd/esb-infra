using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;
using System;

namespace Mediator.Shaparak.PayaTransferInquiry.End.Helpers
{
    public static class CommonHelper
    {
        public static DateTime GetGregorianDate(string date, string time)
        {
            var splitedTime = time.Split('.');
            var realTime = splitedTime[0] + ":" + splitedTime[1];
            var gregorianDate = date.ToGregorianDate();
            var splitedDate = gregorianDate.Split('/');
            var realDate = splitedDate[0] + "/" + splitedDate[2] + "/" + splitedDate[1];
            DateTime.TryParse(realDate + " " + realTime, out DateTime ipgTransactionDate);
            return ipgTransactionDate;
        }

        public static DateTime GetGregorianDate(string dateime)
        {
            var dateimeSplit = dateime.SplitString("-");
            var date = dateimeSplit[0]; // 1399/11/05
            var realTime = dateimeSplit[1].SplitString(".")[0];// 14:51

            var gregorianDate = date.ToGregorianDate();
            var splitedDate = gregorianDate.Split('/');
            var realDate = splitedDate[0] + "/" + splitedDate[2] + "/" + splitedDate[1];
            DateTime.TryParse(realDate + " " + realTime, out DateTime ipgTransactionDate);
            return ipgTransactionDate;
        }

        public static long ConvertShamsiDateTimeToTimeStampInMillisecond(string date)
        {
            var Datetime = date.ToDateTimeWithFormat("yyyy/MM/dd HH:mm:ss:fff");
            var GeorgianDate = date.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd HH:mm:ss:fff", "yyyy-MM-dd HH:mm:ss:fff").ToDateTimeWithFormat("yyyy-MM-dd HH:mm:ss:fff").AddMilliseconds(Datetime.Millisecond);

            var unixStart = new DateTime(1970, 1, 1);
            return (long)Math.Floor((GeorgianDate.ToUniversalTime() - unixStart).TotalMilliseconds);
        }

        public static long? ConvertToTotalMillisecond(DateTime? srtTransactionDate)
        {
            long? transactionDate = null;
            if (srtTransactionDate.HasValue)
            {
                var sourceDate = new DateTime(1970, 1, 1);
                var span = srtTransactionDate.Value.ToUniversalTime() - sourceDate;
                transactionDate = (long)span.TotalMilliseconds;
            }

            return transactionDate;
        }

        public static long GetTotalMillisecondDateTime(string date, string time)
        {
            var sourceDate = new DateTime(1970, 1, 1);
            var ipgTransactionDate = GetGregorianDate(date, time);
            var span = ipgTransactionDate.ToUniversalTime() - sourceDate;
            var transactionDate = (long)span.TotalMilliseconds;
            return transactionDate;
        }

        public static DateTime? TimeStampToLocalTime(this long? date)
        {
            return new DateTime(1970, 1, 1).AddMilliseconds(date.GetValueOrDefault()).ToLocalTime();
        }

        public static int MapStatus1(string status)
        {
            var statusMapping = new Dictionary<int, List<string>>
            {
                { 0,new List<string> {"registered", "confirmed" , "deleted" , "rejected" ,"" } },
                { 1,new List<string> { "sent" , "sent_recieved" , "rct_sent_recieved", "ict_rcvd" } },
                { 2,new List<string> {"ict_acpt" } },
                { 3,new List<string> { "centralbank_rejected", "rct_sent" } },
                { 4 ,new List<string> {  "ict_rjcd"} }
            };
            return statusMapping.Where(x => x.Value.Contains(status)).FirstOrDefault().Key;
        }

        public static int MapStatusForeign(string status)
        {
            var statusMapping = new Dictionary<int, List<string>>
            {
                //{ 0,new List<string> { "ACH_CT_INTERNAL_REGISTER_STATE"} },
                { 1,new List<string> { "ACH_CT_REGISTER_STATE", "ACH_CT_INTERNAL_REGISTER_STATE", "ACH_CT_REGISTER_AND_PAID_STATE", "ACH_CT_CONFIRM_STATE", "ACH_CT_CONFIRM_IN_ACH_BRANCH_STATE", "ACH_CT_WRITTEN_IN_FILE_STATE" } },
                { 2,new List<string> { "ACH_CT_ACCEPTED_BY_RR" } },
                { 3,new List<string> { "ACH_CT_REGISTER_AND_ERROR_STATE", "ACH_CT_REJECTED_BY_REJ_NOT_ISSUED", "ACH_CT_CANCEL_STATE", "ACH_CT_CANCEL_IN_ACH_BRANCH_STATE", "ACH_CT_REJECTED_BY_RR", "ACH_CT_REJECTED_BY_REJ" } },
                { 4 ,new List<string> { "ACH_CT_REJECTED_BY_DEST_BANK_STATE", "ACH_CT_REJECTED_BY_DEST_BANK_STATE_NOT_ISSUED" } }
            };
            return statusMapping.Where(x => x.Value.Contains(status)).FirstOrDefault().Key;
        }
    }
}
