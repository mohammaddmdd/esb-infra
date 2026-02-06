using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Simata.GuaranteeFinalizeCalculator.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Simata.GuaranteeFinalizeCalculator.Models
{
    public class SaftehInputRequestTest
    {
        public string RequestId { get; set; }

        public string ClientInfo { get; set; }
    }

    public class SsoInputRequestTest
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public ResultDataModelTest ResultData { get; set; }
    }
}
