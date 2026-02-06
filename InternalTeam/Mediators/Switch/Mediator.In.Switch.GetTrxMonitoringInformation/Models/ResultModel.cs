using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;
using static Mediator.In.Switch.GetTrxMonitoringInformation.Models.ResponseModel;

namespace Mediator.In.Switch.GetTrxMonitoringInformation.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<Result> ResultData { get; set; }

        public static string Set(Message message, List<DataModel> data = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = Result.Set(data)
            }.ToJson();
        }
    }

    public class Result
    {
        public string Id { get; set; }

        public string DestinationBank { get; set; }

        public string Amount { get; set; }

        public string CardNumber { get; set; }

        public string RsCode { get; set; }

        public string Terminal { get; set; }

        public string ReceivedDate { get; set; }

        public string TransactionType { get; set; }

        public string BranchCode { get; set; }

        public string RecVBankId { get; set; }

        public string ThirdPartyCode { get; set; }

        public string IsFullyReversed { get; set; }

        public string LifeCycle { get; set; }

        public string IssueTracking { get; set; }

        public static List<Result> Set(List<DataModel> data)
        {
            return data?.Select(item => new Result
            {
                Id = item.Id,
                DestinationBank = item.DestinationBank,
                Amount = item.Amount,
                CardNumber = item.CardNumber,
                RsCode = item.RsCode,
                Terminal = item.Terminal,
                ReceivedDate = item.ReceivedDate,
                TransactionType = item.TransactionType,
                BranchCode = item.BranchCode,
                RecVBankId = item.RecVBankId,
                ThirdPartyCode = item.ThirdPartyCode,
                IsFullyReversed = item.IsFullyReversed,
                LifeCycle = item.LifeCycle,
                IssueTracking = item.IssueTracking
            }).ToList();
        }
    }
}
