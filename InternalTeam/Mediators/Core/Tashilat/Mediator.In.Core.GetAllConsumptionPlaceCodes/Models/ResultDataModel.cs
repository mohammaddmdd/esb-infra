using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.GetAllConsumptionPlaceCodes.Models
{
    public class ResultDataModel
    {
        public List<Result> Result { get; set; }
        public static ResultDataModel Set(List responseModel)
        {
            if (responseModel == null || responseModel.ConsumptionPlaceCodeVO == null)
            {
                return null;
            }
            return new ResultDataModel
            {
                Result = responseModel.ConsumptionPlaceCodeVO.Select(c => new Result
                {
                    Code = c.Code,
                    Name = c.Name,
                    CentralBankCode = c.CentralBankCode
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
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CentralBankCode { get; set; }
    }
}
