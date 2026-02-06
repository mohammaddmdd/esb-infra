using Mediator.Ex.Cms.Sahand.SendActivationCode.Shared;
using System;

namespace Mediator.Ex.Cms.Sahand.SendActivationCode.Models.SubModels
{
    public class BusinessExceptionHandler : Exception
    {
        public SahandStatusType Status { get; set; }
        public int RsCode { get; set; }
        public ErrorCode ErrorCode { get; set; }
        public string Message { get; set; }

        public BusinessExceptionHandler(SahandStatusType status, int rsCode, ErrorCode errorCode, string message)
        {
            Status = status;
            RsCode = rsCode;
            ErrorCode = errorCode;
            Message = message;
        }
    }
}
