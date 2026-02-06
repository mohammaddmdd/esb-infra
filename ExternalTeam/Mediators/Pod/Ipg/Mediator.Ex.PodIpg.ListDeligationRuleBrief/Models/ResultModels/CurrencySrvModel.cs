using Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models.ResponseModels;

namespace Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models.ResultModels
{
    public class CurrencySrvResult
    {
        public string Name { get; set; }

        public string Code { get; set; }

        public static CurrencySrvResult Set(CurrencySrv response)
        {
            if (response == null)
                return null;

            return new CurrencySrvResult
            {
                Name = response.Name,
                Code = response.Code
            };
        }
    }
}
