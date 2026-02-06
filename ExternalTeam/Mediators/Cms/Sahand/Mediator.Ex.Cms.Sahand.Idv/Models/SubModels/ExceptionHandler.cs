using Mediator.Ex.Cms.Sahand.Idv.Enums;
using System;

namespace Mediator.Ex.Cms.Sahand.Idv.Models.SubModels
{
    public class BusinessExceptionHandler : Exception
    {
        public Status Status { get; set; }
        public int RsCode { get; set; }
        public ErrorCode ErrorCode { get; set; }
        public string Message { get; set; }

        public BusinessExceptionHandler(Status status, int rsCode, ErrorCode errorCode, string message)
        {
            Status = status;
            RsCode = rsCode;
            ErrorCode = errorCode;
            Message = message;
        }
    }
}