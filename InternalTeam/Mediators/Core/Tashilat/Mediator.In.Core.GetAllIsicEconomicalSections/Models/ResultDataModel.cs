using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.GetAllIsicEconomicalSections.Models
{
    public class ResultDataModel
    {
        public List<ISICVO> Result { get; set; }

        public static ResultDataModel Create(List response)
        {
            if (response == null)
                return null;

            return new ResultDataModel
            {
                Result = response.ISICVO?.Select(x =>
                new ISICVO
                {
                    Code = x.Code,
                    Name = x.Name
                }).ToList()
            };
        }
        public class ISICVO
        {
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public string Code { get; set; }
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public string Name { get; set; }
        }
    }
}
