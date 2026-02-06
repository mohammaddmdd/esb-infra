using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Safteh.FinalizePublishRequestPromissory.Result.Models.SubModels
{
    public class SaftehResult
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public SaftehResultData ResultData { get; set; }
        public List<ErrorItem> ErrorList { get; set; }       
    }
}
