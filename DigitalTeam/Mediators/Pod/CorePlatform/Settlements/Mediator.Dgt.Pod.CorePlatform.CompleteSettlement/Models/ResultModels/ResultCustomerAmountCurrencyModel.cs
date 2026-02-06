using Mediator.Dgt.Pod.CorePlatform.CompleteSettlement.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.CompleteSettlement.Models.ResultModels
{
    public class ResultCustomerAmountCurrency : ResultBaseCurrency
    {
        public static ResultCustomerAmountCurrency Create(ResponseCustomerAmountCurrency data)
        {
            if (data == null)
                return null;

            return new ResultCustomerAmountCurrency()
            {
                Code = data.Code,
                Name = data.Name
            };
        }
    }
}