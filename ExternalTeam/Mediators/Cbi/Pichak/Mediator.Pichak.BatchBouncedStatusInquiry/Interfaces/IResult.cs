using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Pichak.BatchBouncedStatusInquiry.Interfaces
{
    public interface IResult
    {
        bool IsSuccess { get; set; }
        int RsCode { get; set; }
        string Message { get; set; }
        List<ErrorItem> ErrorList { get; set; }
    }
}
