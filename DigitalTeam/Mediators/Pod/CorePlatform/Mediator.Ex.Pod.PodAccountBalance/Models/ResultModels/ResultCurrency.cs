using Mediator.Ex.Pod.PodAccountBalance.ResponseModels;

namespace Mediator.Ex.Pod.PodAccountBalance.Models.ResultModels
{
    public class ResultCurrency
    {
        public string Name { get; set; }

        public string Code { get; set; }

        internal static ResultCurrency Create(ResponseCurrency data)
        {
            if (data == null) return null;
            return new ResultCurrency
            {
                Name = data.Name,
                Code = data.Code
            };
        }
    }
}
