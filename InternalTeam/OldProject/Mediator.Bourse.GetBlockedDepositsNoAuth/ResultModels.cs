using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Bourse.GetBlockedDepositsNoAuth
{
    public interface IResult
    {
        int RsCode { get; set; }
        string Message { get; set; }
        bool IsSuccess { get; set; }
    }   
    public class SuccessResult :  IResult
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public List<Datum> ResultData { get; set; }
        public IResult Set(Message modelMessage, Response model)
        {
            if (model == null)
                return null;
            else
            {
                return new SuccessResult
                {
                    RsCode = modelMessage.RsCode,
                    Message = modelMessage.FaMessage,
                    IsSuccess = modelMessage.RsCode == 1,
                    ResultData = model.Data
                };
            }
        }
    }
    public class FailedResultModel : IResult
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public IResult Set(Message model)
        {
            if (model == null)
                return null;
            else
            {
                return new FailedResultModel
                {
                    RsCode = model.RsCode,
                    Message = model.FaMessage,
                    IsSuccess = model.RsCode == 1
                };
            }
        }
    }
}
