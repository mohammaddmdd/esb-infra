using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Core.CancelMandateRequest.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }
        public static string Set(bool isSuccess, string message, int rsCode, ResponseModel responseModels = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = Result.Set(responseModels),
            }.ToJson();
        }
    }
    public class Result
    {
        public string MandateRequestId { get; set; }
        public string CancelReason { get; set; }
        public string CancelReasonDescription { get; set; }
        public string State { get; set; }
        public static Result Set(ResponseModel responseModel)
        {
            return responseModel == null ? null : new Result
            {
                MandateRequestId = responseModel.MandateRequestId,
                CancelReason = responseModel.CancelReason,
                CancelReasonDescription = responseModel.CancelReasonDescription,
                State = responseModel.State,

            };
        }
    }
}
