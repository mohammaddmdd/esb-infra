using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.CbiLoan.GetCustomerInfoByIDNoOnly.Models.SubModels
{
    public class ResultData
    {
        public List<CustomerInfoResult> CustomerInfoList { get; set; }

        public static ResultData Create(List<CustomerInfo> response)
        {
            if (!response.AnyNotNull())
                return null;

            var customerInfoList = response.Select(CustomerInfoResult.Create).ToList();
            return new ResultData
            {
                CustomerInfoList = customerInfoList
            };
        }
    }
}
