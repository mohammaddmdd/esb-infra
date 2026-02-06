using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResultModels
{
    public class ResultWalletCurrency : ResultBaseCurrency
    {
        public static ResultWalletCurrency Create(ResponseWalletCurrency data)
        {
            if (data == null)
                return null;

            return new ResultWalletCurrency()
            {
                Code = data.Code,
                Name = data.Name
            };
        }
    }
}