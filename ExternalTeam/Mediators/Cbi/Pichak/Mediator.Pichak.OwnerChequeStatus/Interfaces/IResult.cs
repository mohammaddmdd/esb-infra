using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;


namespace Mediator.Pichak.OwnerChequeStatus.Interfaces
{
    public interface IResult
    {
        bool IsSuccess { get; set; }

        int RsCode { get; set; }

        string Message { get; set; }

        List<ErrorItem> ErrorList { get; set; }
    }
}
