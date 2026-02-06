using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Insurance.InsurerData.Models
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
                ResultData = Result.Set(responseModel)
            }.ToJson();
        }
    }

    public class Result
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string LicenseTypeId { get; set; }
       
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string LicenseTypeDescription { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string LicenseConditionId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string LicenseConditionDescription { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string LicenseExpirationId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string LicenseExpirationYears { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CountryCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CountryName { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CityID { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CityName { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string StateId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string StateName { get; set; }


         
       
       
        public static List<Result> Set(List<ResponseModel> responseModel)
        {
            return responseModel?.Select(item => new Result
            {
                LicenseTypeId = item.NoeGovahinamehID,
                LicenseTypeDescription = !string.IsNullOrEmpty(item.NoeGovahinamehID)? item.Sharh:null,
                LicenseConditionId = item.VasilehBinayiID,
                LicenseConditionDescription = !string.IsNullOrEmpty(item.VasilehBinayiID) ? item.Sharh : null,
                LicenseExpirationId = item.ModatEtebarGovahinamehID,
                LicenseExpirationYears = item.Saal,
                CountryCode = !string.IsNullOrEmpty(item.Id)? item.Id:!string.IsNullOrEmpty(item.KeshvarID)? item.KeshvarID: null ,
                CountryName = !string.IsNullOrEmpty(item.Title)? item.Title: !string.IsNullOrEmpty(item.KeshvarNaam)? item.KeshvarNaam: null ,
                CityID = item.ShahrID,
                CityName = item.NaamShahr,
                StateId = item.OstanID,
                StateName = item.NaamOstan,
            }).ToList();
        }
        
    }

   
    
}

