using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.GetAllCustoms.Models
{
    public class ResultData
    {
        public string Code { get; set; }
        public string Id { get; set; }
        public string Name { get; set; }
    }
    public class ResultDataModel
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ResultData> Result { get; set; }

        internal static ResultDataModel Create(List<LoanCustomVO> loanCustomVO)
        {
            if (loanCustomVO == null || !loanCustomVO.Any())
            {
                return null;
            }

            return new ResultDataModel()
            {
                Result = loanCustomVO.Select(x => new ResultData()
                {
                    Code = x?.Code,
                    Id = x?.Id,
                    Name = x?.Name,
                }).ToList()
            };
        }
    }
}





