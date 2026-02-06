using Mediator.Dgt.Pod.CorePlatform.CreditBlockedList.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.CreditBlockedList.Models.ResultModels
{
    public class ResultCurrency
    {
        public string Name { get; set; }

        public string Code { get; set; }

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
