using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.CoreModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.GenerateBillSerialNumber.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }
        public static string Set(bool isSuccess, string message, int rsCode, string serialNumber = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = ResultData.Set(serialNumber)
            }.ToJson();
        }
    }
    public class ResultData
    {
        public string SerialNumber { get; set; }
        public static ResultData Set(string serialNumber = null)
        {
            return string.IsNullOrEmpty(serialNumber) ? null : new ResultData { SerialNumber = serialNumber };
        }
    }
}
