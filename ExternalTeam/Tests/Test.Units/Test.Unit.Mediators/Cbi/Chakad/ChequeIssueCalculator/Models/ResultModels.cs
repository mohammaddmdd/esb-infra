using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCalculator.Models
{
    public class ResultTest
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        public static ResultTest Set(Message message)
        {
            if (message == null)
                return null;

            return new ResultTest
            {
                IsSuccess = true,
                RsCode = message.RsCode,
                Message = message.FaMessage
            };
        }
    }
}
