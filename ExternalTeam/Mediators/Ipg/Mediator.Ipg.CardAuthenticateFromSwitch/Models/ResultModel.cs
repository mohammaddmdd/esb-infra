using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ipg.CardAuthenticateFromSwitch.Models
{
    public class Result
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
    }

    public class SuccessResult : Result
    {
        public string RefrenceNumber { get; set; }
        public string SeqNumber { get; set; }
        public string TransDate { get; set; }
        public int AppliedPinValidationType { get; set; }
        public static SuccessResult Set(CardAuthenticateFromSwitchResult response, Message message)
        {
            if (response == null || message == null)
                return null;

            return new SuccessResult
            {
                IsSuccess = response.IsSuccess,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                RefrenceNumber = response.RefrenceNumber,
                SeqNumber = response.SeqNumber,
                TransDate = response.TransDate,
                AppliedPinValidationType = response.ResultData
            };
        }
    }

    public class FailedResult : Result
    {
        public static FailedResult Set(Message message)
        {
            if (message == null)
                return null;

            return new FailedResult
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage,
            };
        }
    }
}
