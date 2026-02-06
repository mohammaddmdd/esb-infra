using Mediator.Ex.Pod.PodTransfer.Models.ResponseModels;

namespace Mediator.Ex.Pod.PodTransfer.Models.ResultModels
{
    public class ResultCurrency
    {
        public string Name { get; set; }

        public string Code { get; set; }

        internal static ResultCurrency Create(ResponseCurrency data)
        {
            if (data == null) return null;

            return new ResultCurrency()
            {
                Code = data.Code,
                Name = data.Name,
            };
        }
    }
}
