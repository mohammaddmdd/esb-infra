using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResultModels
{
    public class ResultCurrency : ResultBaseCurrency
    {
        public static ResultCurrency Create(ResponseCurrency data)
        {
            if (data == null)
                return null;

            return new ResultCurrency()
            {
                Code = data.Code,
                Name = data.Name
            };
        }
    }
}