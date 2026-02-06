using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.External.Pichak.TransferCheque.End.Models
{
   public class ResultModel
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message{ get; set; }
        public string RequestTraceId{ get; set; }
        public string ResultCode { get; set; }
        public static string Set(PureResultModel pureResultModel)
        {
            return new ResultModel
            {
                IsSuccess= pureResultModel.IsSuccess,
                Message=pureResultModel.Message,
                RsCode= pureResultModel.RsCode,
                RequestTraceId= pureResultModel.ResultData?.RequestTraceId,
                ResultCode = pureResultModel.ResultData?.ResultCode
            }.ToJson();
        }
    }
}
