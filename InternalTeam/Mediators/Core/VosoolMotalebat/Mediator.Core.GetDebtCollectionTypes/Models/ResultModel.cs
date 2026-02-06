using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Core.GetDebtCollectionTypes
{
    public class ResultModel
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ResultDataModel> ResultData { get; set; }

        public static string Set(bool isSuccess, int rsCode, string message, List<DCTypeServiceDTO> dCTypeServiceDTO = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                RsCode = rsCode,
                Message = message,
                ResultData = ResultDataModel.Set(dCTypeServiceDTO)
            }.ToJson();
        }
    }

    public class ResultDataModel
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public static List<ResultDataModel> Set(List<DCTypeServiceDTO> dCTypeServiceDTO)
        {
            if (dCTypeServiceDTO == null)
                return null;

            return dCTypeServiceDTO.Select(d => new ResultDataModel
            {
                Code = d.Code,
                Title = d.Title
            }).ToList();
        }
    }
}
