using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.CbiLoan.GetCustomerInfoByIDNoOnlyVC.Models.SubModels
{
    public class ResultData
    {
        public List<CustomerInfoVCResult> CustomerInfoVCList { get; set; }

        public static ResultData Create(List<CustomerInfoVC> response)
        {
            if (!response.AnyNotNull())
                return null;

            var customerInfoList = response.Select(CustomerInfoVCResult.Create).ToList();
            return new ResultData
            {
                CustomerInfoVCList = customerInfoList
            };
        }
    }
}
