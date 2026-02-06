using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.Sftp.FileUpload.Models
{
    public class Result
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        public static Result Set(Message message)
        {
            if (message == null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1
            };
        }
    }

    public class SuccessfulResult : Result
    {
        public ResultData ResultData { get; set; }

        public static Result Set(Message message, string path, List<string> filenames)
        {
            if (message == null)
                return null;

            return new SuccessfulResult
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                ResultData = ResultData.Set(path, filenames)
            };
        }

    }
}
