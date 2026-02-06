using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.TopUpGeneral.Confirmation.Models.SubModels;

namespace Mediator.Ex.TopUpGeneral.Confirmation.Models
{
    public class Response
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResponseData ResultData { get; set; }
    }
}
