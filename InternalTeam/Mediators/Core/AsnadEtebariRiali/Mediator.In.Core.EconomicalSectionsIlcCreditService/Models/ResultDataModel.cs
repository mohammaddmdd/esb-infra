using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.EconomicalSectionsIlcCreditService.Models
{
    public class ResultData
    {
        public string Name { get; set; }
        public string Code { get; set; }

    }
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }
        public static ResultDataModel Create(List responseModel)
        {
            return new ResultDataModel()
            {
                Result = responseModel?.IlcCreditEconomicalSectionsVO?.Select(x => new ResultData() { Code = x.Code, Name = x.Name, }).ToList()
            };
        }
    }
}


