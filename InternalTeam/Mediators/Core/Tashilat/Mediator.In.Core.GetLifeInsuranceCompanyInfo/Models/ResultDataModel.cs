using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.GetLifeInsuranceCompanyInfo.Models
{
    public class ResultDataModel
    {
        public List<LifeInsuranceInfo> Result { get; set; }

        public static ResultDataModel Create(List response)
        {
            if (response == null)
                return null;

            return new ResultDataModel
            {
                Result = response.LifeInsuranceInfoVO?.Select(x =>
                new LifeInsuranceInfo
                {
                    Code = x.Code,
                    Name = x.Name
                }).ToList()
            };
        }
        public class LifeInsuranceInfo
        {
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public string Code { get; set; }
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public string Name { get; set; }
        }
    }
}