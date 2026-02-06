using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Test.Unit.Mediators.Cbi.Simata.EndorsementFinalizeCalculator.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Simata.EndorsementFinalizeCalculator.Models
{
    public class InputRequestTest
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

        public ResultDataTest ResultData { get; set; }
    }
}
