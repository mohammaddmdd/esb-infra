using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.SearchNonVojohLoanType.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<Result> ResultData { get; set; }

        public static string Set(bool isSuccess, string message, int rsCode, List responseModel = null)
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
        public bool HasGrantDeposit { get; set; }
        public string Description { get; set; }
        public List<GrantCondition> GrantCondition { get; set; }

        public static List<Result> Set(List responseModel)
        {
            return responseModel?.LoanTypeVO?.Select(item => new Result
            {
                LoanTypeCode = item.Code,
                HasGrantDeposit = item.HasGrantDeposit,
                Description = item.Description,
                GrantCondition = item.GrantConditionVOS?.GrantConditionVO?.Select(grantCondition => new GrantCondition
                {
                    MinimumContractAmount = grantCondition.MinimumAmount,
                    MaximumContractAmount = grantCondition.MaximumAmount,
                    MinimumContractDuration = grantCondition.MinimumContractDuration,
                    MaximumContractDuration = grantCondition.MaximumContractDuration,
                    NeededAssurancePercent = grantCondition.NeededAssurancePercent,
                    EconomicalSection = grantCondition.EconomicalSection,
                    Title = grantCondition.Title,
                    PaymentType = grantCondition.PaymentType,
                    GrantType = grantCondition.GrantType 
                }).ToList()
            }).ToList();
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
        public string Title { get; set; }
        public string GrantType { get; set; }
        public string PaymentType { get; set; }

    }
}
