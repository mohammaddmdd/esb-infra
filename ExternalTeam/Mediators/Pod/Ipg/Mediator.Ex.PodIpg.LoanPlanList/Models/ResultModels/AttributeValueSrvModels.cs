using Mediator.Ex.PodIpg.LoanPlanList.Models.ResponseResultModels;
using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.LoanPlanList.Models.ResultModels
{
    public class AttributeValueSrvResult
    {
        public string Code { get; set; }

        public string Name { get; set; }

        public string Value { get; set; }
        public static AttributeValueSrvResult Set(AttributeValueSrv response)
        {
            if (response == null)
                return null;

            return new AttributeValueSrvResult
            {
                Code = response.Code,
                Name = response.Name,
                Value = response.Value
            };
        }
    }
}
