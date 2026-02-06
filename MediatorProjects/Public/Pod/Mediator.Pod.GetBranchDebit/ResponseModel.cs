using System.Collections.Generic;

namespace Mediator.Pod.GetBranchDebit
{
    public class ResponseModel
    {
        public string hasError { get; set; }
        public string messageId { get; set; }
        public string referenceNumber { get; set; }
        public string message { get; set; }
        public string errorCode { get; set; }
        public string count { get; set; }
        public string ott { get; set; }
        public Result result { get; set; }

    }
    public class Result
    {
        public string result { get; set; }
        public object header { get; set; }
        public string statusCode { get; set; }
    }
    public class BranchDebitModel
    {
        public string timeStamp { get; set; }
        public string status { get; set; }
        public string sessionKey { get; set; }
        public string message { get; set; }
        public Data data { get; set; }
        public List<Error> error { get; set; }
        public string traceno { get; set; }
    }
    public class Error
    {
        public string errorCode { get; set; }
        public string errorMsg { get; set; }
    }
    public class Data
    {
        public string bill_identifier { get; set; } = "0";
        public string payment_identifier { get; set; } = "0";
        public string total_bill_debt { get; set; } = "0";
        public string other_account_debt { get; set; } = "0";
        public string total_register_debt { get; set; } = "0";
        public string payment_dead_line { get; set; } = "";
        public string last_read_date { get; set; } = "";
    }
}