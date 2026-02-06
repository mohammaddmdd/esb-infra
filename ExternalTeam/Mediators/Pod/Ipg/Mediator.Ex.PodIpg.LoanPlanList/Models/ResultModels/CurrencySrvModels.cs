using Mediator.Ex.PodIpg.LoanPlanList.Models.ResponseResultModels;
using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.LoanPlanList.Models.ResultModels
{   
    public class CurrencySrvResult
    {
        public string Code { get; set; }

        public string Name { get; set; }

        public static CurrencySrvResult Set(CurrencySrv response)
        {
            if (response == null)
                return null;
            return new CurrencySrvResult
            {
                Code = response.Code,
                Name = response.Name
            };
        }
    }
}
