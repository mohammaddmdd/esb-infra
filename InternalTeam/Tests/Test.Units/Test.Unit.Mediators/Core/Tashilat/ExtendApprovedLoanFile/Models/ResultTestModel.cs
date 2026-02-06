using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.Tashilat.ExtendApprovedLoanFile.Models
{
    internal class ResultTest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static ResultTest Create(Message message)
        {
            if (message == null)
                return null;

            return new ResultTest()
            {
                IsSuccess = message.RsCode == RsCodeResource.SuccessResult.ToSafeInt(),
                RsCode = message.RsCode,
                Message = message.FaMessage,
            };
        }
    }
}
