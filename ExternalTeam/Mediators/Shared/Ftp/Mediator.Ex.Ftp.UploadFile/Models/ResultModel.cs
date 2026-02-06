using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Ftp.UploadFile.Models
{
    public class Result
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        public static Result Create(Message message)
        {
            if (message == null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage
            };
        }
    }

    public class SuccessResult: Result
    {
        public ResultData ResultData { get; set; }

        public static Result Create(Message message,string path,string filename)
        {
            if (message == null)
                return null;

            return new SuccessResult
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                ResultData = ResultData.Set(path, filename)
            };
        }

    }
}
