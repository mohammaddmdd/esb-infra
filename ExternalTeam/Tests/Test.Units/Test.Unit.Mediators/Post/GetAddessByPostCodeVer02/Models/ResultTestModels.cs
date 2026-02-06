using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Test.Unit.Mediators.Post.GetAddessByPostCodeVer02.Builders.Models
{
    public class ResultTest
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<object> ResultData { get; set; }

        public static ResultTest Set(Message message, List<object> responseObj)
        {
            if (message == null)
                return null;

            return new ResultTest()
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = responseObj
            };
        }
    }
}
