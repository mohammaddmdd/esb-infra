using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Models.ResultModels
{
    public class ResultData
    {

        [Description("زمان درخواست")]
        public string RequestDateTime { get; set; }

        [Description("كد رهگيري درخواست")]
        public string RequestInfo { get; set; }
    }
}
