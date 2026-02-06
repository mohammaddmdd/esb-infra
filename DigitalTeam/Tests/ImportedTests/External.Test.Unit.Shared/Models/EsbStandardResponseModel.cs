using Newtonsoft.Json;
using ServiceBus.ApiGateway.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Test.Unit.Shared.Models
{
    public class EsbStandardResponse
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
    }
    public class EsbStandardSuccessResponse<T> : EsbStandardResponse
    {
        public T ResultData { get; set; }
    }

    public class EsbStandardUnsuccessResponse : EsbStandardResponse
    {

    }
}