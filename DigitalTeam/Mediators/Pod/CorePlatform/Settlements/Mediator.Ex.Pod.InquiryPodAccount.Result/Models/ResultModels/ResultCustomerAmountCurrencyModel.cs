using Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultInquiryPodAccountModels;

namespace Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultModels
{
    public class ResultCustomerAmountCurrency : ResultBaseCurrency
    {
        public static ResultCustomerAmountCurrency Create(ResultInquiryAccount data)
        {
            if (data == null)
                return null;

            return new ResultCustomerAmountCurrency() { };
        }
    }
}