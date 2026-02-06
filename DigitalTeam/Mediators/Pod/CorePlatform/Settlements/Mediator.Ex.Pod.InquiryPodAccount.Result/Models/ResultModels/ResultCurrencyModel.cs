using Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultInquiryPodAccountModels;

namespace Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultModels
{
    public class ResultCurrency : ResultBaseCurrency
    {
        public static ResultCurrency Create(ResultInquiryAccount data)
        {
            if (data == null)
                return null;

            return new ResultCurrency() { };
        }
    }
}