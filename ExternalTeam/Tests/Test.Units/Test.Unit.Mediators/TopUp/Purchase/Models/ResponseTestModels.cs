using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Test.Unit.Mediators.TopUp.Purchase.Models.SubModels;

namespace Test.Unit.Mediators.TopUp.Purchase.Models
{
    public class ResponseTest
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResponseDataTest ResultData { get; set; }
    }
}
