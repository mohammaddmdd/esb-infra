
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Test.Unit.Mediators.Cbi.Sayah.GetFollowCd.Models
{
    public class ResultTest
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResultDataTest ResultData { get; set; }

        public static ResultTest SetFailed(Message message, List<ErrorItem> errors)
        {
            if (message == null)
                return null;

            return new ResultTest()
            {
                IsSuccess = false,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errors
            };
        }

        public static ResultTest SetSuccess(Message message, SuccessGetFollowCDResultTest response)
        {
            if (message == null)
                return null;

            return new ResultTest()
            {
                IsSuccess = true,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataTest.Set(response)
            };
        }
    }

    public class ResultDataTest
    {
        public string FollowCode { get; set; }

        public static ResultDataTest Set(SuccessGetFollowCDResultTest response)
        {
            if (response == null)
                return null;

            return new ResultDataTest()
            {
                FollowCode = response.ReturnValue
            };
        }
    }
}
