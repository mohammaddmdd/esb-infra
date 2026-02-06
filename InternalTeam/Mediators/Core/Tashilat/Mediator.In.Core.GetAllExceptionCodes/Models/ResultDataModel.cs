using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.GetAllExceptionCodes.Models
{
    public class ResultDataModel
    {
        public List<Result> Result { get; set; }
        public static ResultDataModel Set(List responseModel)
        {
            if (responseModel == null || responseModel.ExceptionCodeVO == null)
            {
                return null;
            }
            return new ResultDataModel
            {
                Result = responseModel.ExceptionCodeVO.Select(e => new Result
                {
                    NumberCode = e.NumberCode,
                    Name = e.Name,
                    Code = e.Code
                }).ToList()
            };
        }
    }
    public class Result
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string NumberCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Code { get; set; }
    }
}
