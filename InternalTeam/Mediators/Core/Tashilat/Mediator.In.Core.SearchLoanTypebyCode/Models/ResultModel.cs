using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.SearchLoanTypebyCode.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }

        public static string Set(bool isSuccess, string message, int rsCode, LoanTypeVO responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = Result.Set(responseModel)
            }.ToJson();
        }
    }

    public class Result
    {
        public string LoanTypeCode { get; set; }
        public string PaymentMainDepositNumber { get; set; }
        public string MainDepositNumber { get; set; }
        public bool HasGrantDeposit { get; set; }
        public string MainBranchCode { get; set; }
        public string PaymentMainBranchCode { get; set; }
        public string Description { get; set; }
        public List<GrantCondition> GrantCondition { get; set; }

        public static Result Set(LoanTypeVO responseModel)
        {
            return responseModel == null ? null : new Result
            {
                LoanTypeCode = responseModel.Code,
                PaymentMainDepositNumber = responseModel.PaymentMainDepositNumber,
                MainDepositNumber = responseModel.MainDepositNumber,
                HasGrantDeposit = responseModel.HasGrantDeposit,
                MainBranchCode = responseModel.MainBranchCode,
                PaymentMainBranchCode = responseModel.PaymentMainBranchCode,
                Description = responseModel.Description,

                GrantCondition = responseModel?.GrantConditionVOS?.GrantConditionVO?.Select(item => new GrantCondition
                {
                    MinimumContractAmount = item.MinimumAmount,
                    MaximumContractAmount = item.MaximumAmount,
                    MinimumContractDuration = item.MinimumContractDuration,
                    MaximumContractDuration = item.MaximumContractDuration,
                    NeededAssurancePercent = item.NeededAssurancePercent,
                    EconomicalSection = item.EconomicalSection,
                    GuarantorCount = item.GuarantorCount,
                    Title = item.Title,
                    GrantType = item.GrantType,
                    PaymentType = item.PaymentType,
                    ConfirmTypes = item.ConfirmTypes?.KeyValueDTO?.Select(c => new KeyValue
                    { Key = c.Key, Value = c.Value }).ToList(),
                    AssuranceType = item.AssuranceType?.KeyValueDTO?.Select(a => new KeyValue
                    { Key = a.Key, Value = a.Value }).ToList(),
                }).ToList()
            };
        }
    }

    public class GrantCondition
    {
        public string MinimumContractAmount { get; set; }
        public string MaximumContractAmount { get; set; }
        public string MinimumContractDuration { get; set; }
        public string MaximumContractDuration { get; set; }
        public string NeededAssurancePercent { get; set; }
        public string EconomicalSection { get; set; }
        public string GuarantorCount { get; set; }
        public string Title { get; set; }
        public string GrantType { get; set; }
        public string PaymentType { get; set; }
        public List<KeyValue> ConfirmTypes { get; set; }
        public List<KeyValue> AssuranceType { get; set; }
    }
    public class KeyValue
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
}
