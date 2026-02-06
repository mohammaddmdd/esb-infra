using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Insurance.InsuranceBasisData.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<Result> ResultData { get; set; }

        public static string Set(Message message, List<ResponseModel> responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = Result.Set(responseModel)
            }.ToJson();
        }
    }

    public class Result
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ColorId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Color { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string PlaqueType { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Plaque { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<VehicleTypeListModel> VehicleTypeList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TruckId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TruckName { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string VehicleType { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string VehicleTypeName { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string PleaqueSerialId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string PleaqueSerial { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string State { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IssuancePlanId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IssuancePlan { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string InsuranceType { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Active { get; set; }

        public partial class VehicleTypeListModel
        {
            public string VehicleTypeCode { get; set; }
        }

        public static List<Result> Set(List<ResponseModel> responseModel)
        {
            return responseModel?.Select(item => new Result
            {
                //color
                ColorId = item.RangID,
                Color = !string.IsNullOrEmpty(item.RangID) ? item.Naam : null,
                //plaque
                PlaqueType = item.NoePelakID,
                Plaque = !string.IsNullOrEmpty(item.NoePelakID) ? item.Sharh : null,
                VehicleTypeList = item.NoeVasilehList?.Select(item => new VehicleTypeListModel { VehicleTypeCode = item.NoeVasilehID }).ToList(),
                //truck
                TruckId = item.OtaghBarID,
                TruckName = item.OtaghBar,
                //vehicle
                VehicleType = item.NoeVasilehID,
                VehicleTypeName = !string.IsNullOrEmpty(item.NoeVasilehID) ? item.Sharh : null,
                //serial
                PleaqueSerialId = item.SeryalPelakID,
                PleaqueSerial = item.Seryal,
                State = item.ShahrestanPelak,
                //issuancePlan
                IssuancePlanId = item.TarhSodoorID,
                IssuancePlan = !string.IsNullOrEmpty(item.TarhSodoorID) ? item.Naam : null,
                InsuranceType = item.NoeBimehID,
                Active = item.Faal
            }).ToList();
        }
    }
}
