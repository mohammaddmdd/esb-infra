using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Insurance.TipKhodro.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
      
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<Result> ResultData { get; set; }
        

        public static string Set(bool isSuccess, string message, int rsCode, List<ResponseModel> responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = isSuccess? Result.Set(responseModel):null 
            }.ToJson();
        }
    }

    public class Result
    {
        public int TypeId { get; set; }
        public string TypeName { get; set; }
        public int SystemID { get; set; }
        public int BrandID { get; set; }
        public string BrandName { get; set; }
        public int VehicleType { get; set; }
        public int Capacity { get; set; }
       
        public static List<Result> Set(List<ResponseModel> responseModel)
        {
            return responseModel?.Select(x => new Result
            {
                TypeId = x.TypeId,
                TypeName = x.Type,
                SystemID = x.SystemID,
                BrandID = x.BrandID,
                BrandName = x.Brand,
                VehicleType = x.NoeVasilehID,
                Capacity = x.Zarfiat
            }).ToList();
        }
        
    }

   
    
}

