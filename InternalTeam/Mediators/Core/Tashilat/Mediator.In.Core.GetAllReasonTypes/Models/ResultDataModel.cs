using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.GetAllReasonTypes.Models
{
    public class ResultDataModel
    {
        public List<Result> Result { get; set; }
        public static ResultDataModel Set(List responseModel)
        {
            if (responseModel == null || responseModel.ReasonTypeVO == null)
            {
                return null;
            }
            return new ResultDataModel
            {
                Result = responseModel.ReasonTypeVO.Select(r => new Result
                {
                    Code = r.Code,
                    Name = r.Name
                }).ToList()
            };
        }
    }
    public class Result
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Code { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }
    }
}
