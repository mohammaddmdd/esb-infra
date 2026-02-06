using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ard.FixedPasswordVerification
{
    public interface IResult
    {
        int RsCode { get; set; }
        string Message { get; set; }
        bool IsSuccess { get; set; }
    }

    public class ResultModel: IResult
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
                return new ResultModel
                {
                    RsCode = model.RsCode,
                    Message = model.FaMessage,
                    IsSuccess = model.RsCode == 1
                };
            }
        }
    }
}
