﻿using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.In.Core.BlockWithdraw.End.Models
{

    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public string BlockOrUnBlockLetterId { get; set; }
        public string TransactionDate { get; set; }

        public static string SetSuccessModel(string message, int rsCode, string blockOrUnBlockLetterId, string blockOrUnBlockLetterIdblockOrUnBlockLetterId)
        {
            return new ResultModel
            {
                IsSuccess = true,
                BlockOrUnBlockLetterId = blockOrUnBlockLetterId,
                TransactionDate = blockOrUnBlockLetterId.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd-HH:mm.ss.fff", "yyyy/MM/dd HH:mm:ss"),
                RsCode = rsCode,
                Message = message,
            }.ToJson();
        }
    }
}