using Mediator.Dgt.PodDgt.GetBlockInfo.Models.ResponseModels;
namespace Mediator.Dgt.PodDgt.GetBlockInfo.Models.ResultModels
{
    public class ResultCurrency
    {
        public string Name { get; set; }

        public string Code{ get; set; }

        public static ResultCurrency Create(ResponseCurrency data)
        {
            if (data == null)
                return null;

            return new ResultCurrency()
            {
                Name = data.Name,
                Code = data.Code,
            };
        }
    }
}
