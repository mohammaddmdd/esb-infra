using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.GetAllIsicEconomicalSectionsByLoanTypeAndEconomicalSection.Models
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
            public string Code { get; set; }
            public string Name { get; set; }
        }
    }
}