using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.GetInterestRateByLoanTypeCode.Models
{
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null || response.GrantConditionNameAndInterestRateVOS == null || !response.GrantConditionNameAndInterestRateVOS.GrantConditionNameAndInterestRateVO.AnyNotNull())
            {
                return null;
            }

            return new ResultDataModel
            {
                Result = response.GrantConditionNameAndInterestRateVOS.GrantConditionNameAndInterestRateVO.Select
                         (x => new ResultData { InterestRate = x.InterestRate, Title = x.Title }).ToList()

            };
        }
    }

    public class ResultData
    {
        public string InterestRate { get; set; }
        public string Title { get; set; }

    }
}