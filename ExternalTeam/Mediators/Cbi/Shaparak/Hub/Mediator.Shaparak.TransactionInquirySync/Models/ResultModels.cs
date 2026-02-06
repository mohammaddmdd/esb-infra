using System;
using Mediator.Shaparak.TransactionInquirySync.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ResultData = Mediator.Shaparak.TransactionInquirySync.Models.SubModels.ResultData;

namespace Mediator.Shaparak.TransactionInquirySync.Models
{
    public interface IResult
    {
        int RsCode { get; set; }
        string Message { get; set; }
        bool IsSuccess { get; set; }
    }

    public class FailedResult : IResult
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public static IResult Set(Message model)
        {
            if (model == null)
                return null;

            return new FailedResult
            {
                RsCode = model.RsCode,
                Message = model.FaMessage,
                IsSuccess = model.RsCode == 1
            };
        }
    }

    public class SuccessResult : IResult
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public ResultData ResultData { get; set; }

        public static IResult Set(Message modelMessage, PayOrderResultData model, string tid, TransactionState? state)
        {
            if (modelMessage == null)
                return null;
            return new SuccessResult
            {
                RsCode = modelMessage.RsCode,
                Message = modelMessage.FaMessage,
                IsSuccess = modelMessage.RsCode == 1,
                ResultData = ResultData.Set(model, tid, state)
            };
        }

        public static IResult Set(Message modelMessage, string tid, long? amount, DateTime? reqDateTime, TransactionState? state)
        {
            if (modelMessage == null)
                return null;
            return new SuccessResult
            {
                RsCode = modelMessage.RsCode,
                Message = modelMessage.FaMessage,
                IsSuccess = modelMessage.RsCode == 1,
                ResultData = ResultData.Set(tid, amount, reqDateTime, state)
            };
        }
    }

    public class PayOrderResult : IResult
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public PayOrderResultData ResultData { get; set; }
    }
}
