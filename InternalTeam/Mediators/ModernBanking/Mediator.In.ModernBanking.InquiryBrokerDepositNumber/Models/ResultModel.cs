using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.ModernBanking.InquiryBrokerDepositNumber.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }
        public static string Set(Message message, Data data = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = data == null ? null : Result.Set(data)
            }.ToJson();
        }
    }
    public class Result
    {
        public string DepositNumber { get; set; }
        public int BrokerId { get; set; }
        public BrokerAssignmentState State { get; set; }
        public static Result Set(Data data = null)
        {
            return new Result
            {
                DepositNumber = data.DepositNumber,
                BrokerId = data.BrokerId,
                State = data.State
            };
        }
    }
}