using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.GetEconomicalSection.Models
{
   public class ResultDataModel
    {
        public List<CreateLoanFileEconomicalSection> Result { get; set; }

        public static ResultDataModel Create(List response)
        {
            if (response == null)
                return null;

            return new ResultDataModel
            {
                Result = response.CreateLoanFileEconomicalSectionVO?.Select(x =>
                new CreateLoanFileEconomicalSection
                {
                    Code = x.Code,
                    Name = x.Name
                }).ToList()
            };
        }
        public class CreateLoanFileEconomicalSection
        {
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public string Code { get; set; }
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public string Name { get; set; }
        }
    }
}
