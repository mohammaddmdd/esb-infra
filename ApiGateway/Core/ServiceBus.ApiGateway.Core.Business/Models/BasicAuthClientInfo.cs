using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class BasicAuthClientInfo
    {
        public string gateIndex;

        public string gateType;


        public bool gateTypeFieldSpecified;

        public string sequence;

        public userCredentials userCredentials;

        internal bool IsValid()
        {
            if (string.IsNullOrWhiteSpace(gateIndex))
            {
                object[] dataArray = {
                    "description", @"",
                    "errorCode", "101002",
                    "errorMessage", "شاخص درگاه نادرست است",
                    "exceptionDate", DateTime.Now.GetShamsiDateString(),
                    "exceptionTime", DateTime.Now.GetTimeString()
                };
                throw ASManagerGateException.NotLoginError("GetTimeString", "NO_ACCESS", dataArray);
            }

            if (string.IsNullOrWhiteSpace(userCredentials.userName))
            {
                object[] dataArray = {
                    "description", @"",
                    "errorCode", "101007",
                    "errorMessage", "نام کاربری را ارسال نمایید",
                    "exceptionDate", DateTime.Now.GetShamsiDateString(),
                    "exceptionTime", DateTime.Now.GetTimeString() };
                throw ASManagerGateException.NotLoginError("نام کاربری را ارسال نمایید", "NO_ACCESS", dataArray);
            }

            if (string.IsNullOrWhiteSpace(userCredentials.userPassword))
            {
                object[] dataArray = {
                    "description", @"",
                    "errorCode", "101008",
                    "errorMessage", "کلمه عبور را ارسال نمایید",
                    "exceptionDate", DateTime.Now.GetShamsiDateString(),
                    "exceptionTime", DateTime.Now.GetTimeString() };
                throw ASManagerGateException.NotLoginError("کلمه عبور را ارسال نمایید", "NO_ACCESS", dataArray);
            }

            if (string.IsNullOrWhiteSpace(gateType))
            {
                object[] dataArray = {
                    "description", @"",
                    "errorCode", "101003",
                    "errorMessage", "نوع درگاه را ارسال نمایید",
                    "exceptionDate", DateTime.Now.GetShamsiDateString(),
                    "exceptionTime", DateTime.Now.GetTimeString() };
                throw ASManagerGateException.NotLoginError("نوع درگاه را ارسال نمایید", "NO_ACCESS", dataArray);
            }

            //if (string.IsNullOrWhiteSpace(gateIndex))
            //{
            //    object[] dataArray = {
            //        "description", @"",
            //        "errorCode", "101002",
            //        "errorMessage", "شاخص درگاه نادرست است",
            //        "exceptionDate", DateTime.Now.GetShamsiDateString(),
            //        "exceptionTime", DateTime.Now.GetTimeString() };
            //    throw ASManagerGateException.NotLoginError("نوع درگاه را ارسال نمایید", "NO_ACCESS", dataArray);
            //}
            return true;
        }
    }

    public enum gateType
    {
        ATM,
        BRANCH,
        INTRANET,
        MOBILE,
        TELEPHONE,
        KIOSK,
        POS,
        INTERNET,
        PINPAD,
        ABERBANK,
    }

    public class userCredentials
    {
        public string userName { get; set; }
        public string userPassword { get; set; }
    }
}
