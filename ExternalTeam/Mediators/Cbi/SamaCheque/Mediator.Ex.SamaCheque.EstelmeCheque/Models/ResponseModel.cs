using Mediator.Ex.SamaCheque.EstelmeCheque.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.ComponentModel;

namespace Mediator.Ex.SamaCheque.EstelmeCheque.Models
{
    public class Response
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public ResponseData ResultData { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
    }
}
