using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Models.ResultDataModels;
using Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Models.ResponseModels;

namespace Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Models.ResultModels
{
    public class ResultTest
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResultDataTest ResultData { get; set; }

        internal static ResultTest CreateSuccess(Message message, ResponseTest response)
        {
            if (message == null) return null;

            return new ResultTest()
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                ResultData = ResultDataTest.Set(response)
            };
        }
    }
}
