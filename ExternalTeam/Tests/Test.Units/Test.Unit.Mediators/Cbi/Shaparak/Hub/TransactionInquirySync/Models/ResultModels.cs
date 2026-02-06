using System;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.TransactionInquirySync.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.TransactionInquirySync.Models
{
    public interface IResult
    {
        int RsCode { get; set; }
        string Message { get; set; }
        bool IsSuccess { get; set; }
    }

    public class FailedResultTest : IResult
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public static IResult Set(Message model)
        {
            if (model == null)
                return null;

            return new FailedResultTest
            {
                RsCode = model.RsCode,
                Message = model.FaMessage,
                IsSuccess = model.RsCode == 1
            };
        }
    }

    public class SuccessResultTest : IResult
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public ResultDataTest ResultData { get; set; }

        public static IResult Set(Message modelMessage, PayOrderResultDataTest model, string tid, TransactionState? state)
        {
            if (modelMessage == null)
                return null;
            return new SuccessResultTest
            {
                RsCode = modelMessage.RsCode,
                Message = modelMessage.FaMessage,
                IsSuccess = modelMessage.RsCode == 1,
                ResultData = ResultDataTest.Set(model, tid, state)
            };
        }

        public static IResult Set(Message modelMessage, string tid, long? amount, DateTime? reqDateTime, TransactionState? state)
        {
            if (modelMessage == null)
                return null;
            return new SuccessResultTest
            {
                RsCode = modelMessage.RsCode,
                Message = modelMessage.FaMessage,
                IsSuccess = modelMessage.RsCode == 1,
                ResultData = ResultDataTest.Set(tid, amount, reqDateTime, state)
            };
        }
    }

    public class PayOrderResultTest : IResult
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public PayOrderResultDataTest ResultData { get; set; }
    }
}
