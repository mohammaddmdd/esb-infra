using Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultInquiryPodAccountModels;

namespace Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultModels
{
    public class ResultWalletCurrency : ResultBaseCurrency
    {
        public static ResultWalletCurrency Create(ResultInquiryAccount data)
        {
            if (data == null)
                return null;

            return new ResultWalletCurrency() { };
        }
    }
}