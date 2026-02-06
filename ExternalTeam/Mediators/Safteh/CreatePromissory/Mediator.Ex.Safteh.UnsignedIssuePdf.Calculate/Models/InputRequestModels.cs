using Mediator.Ex.Safteh.UnsignedIssuePdf.Calculate.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Ex.Safteh.UnsignedIssuePdf.Calculate.Models
{
    public class InputRequest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public CreatePromissoryResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }
    }
}
