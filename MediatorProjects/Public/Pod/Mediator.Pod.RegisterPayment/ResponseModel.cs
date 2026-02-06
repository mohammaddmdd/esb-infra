using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Pod.RegisterPayment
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
    public class RegisterPaymentModel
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
        public string id { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string userName { get; set; }
        public string password { get; set; }
        public string token { get; set; }
        public string expireDate { get; set; }
    }
}
