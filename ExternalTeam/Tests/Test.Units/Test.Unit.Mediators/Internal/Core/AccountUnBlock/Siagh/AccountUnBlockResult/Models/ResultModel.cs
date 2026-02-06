using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;

namespace Test.Unit.Mediators.Internal.Core.AccountUnBlock.Siagh.AccountUnBlockResult.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        public static string Set(Message message)
        {
            return new Result
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage,
            }.ToJson();
        }
    }
}