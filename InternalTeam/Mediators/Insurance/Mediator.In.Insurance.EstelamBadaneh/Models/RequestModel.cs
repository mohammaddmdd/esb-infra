using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.In.Insurance.EstelamBadaneh.Models
{
   public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string InsuranceType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(YYYY/MM/DD HH:MM:SS:FFF)")]
        public string StartDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(YYYY/MM/DD HH:MM:SS:FFF)")]
        public string EndDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string ZeroKilometer { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD HH:MM:SS:FFF)")]
        public string BuyDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD HH:MM:SS:FFF)")]
        public string DeliverDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string TypeId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string UsedType { get; set; }
       
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string TruckId { get; set; }
      
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string PlaqueType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string ManufactoringCalenderType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string ManufactoringYear { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string EquipmentValue { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string VehicleValue { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string NonDamagedDiscount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string MainCover { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string Feranchise { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string AggreementCode { get; set; }

        public List<long> IssuancePlanList { get; set; }

        public List<SupplementaryCoverage> SupplementaryCoverage { get; set; }

        public List<ExtraEquipment> ExtraEquipment { get; set; }
    }

    public class SupplementaryCoverage
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string NonDamagedDiscountOfSupplementary { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string SubjectOfDiscount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string SupplementaryCoverageId { get; set; }
    }

    public class ExtraEquipment
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string ExtraEquipmentId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string Value { get; set; }

        public string Description { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string Fabric { get; set; }
    }

    public class PoosheshTakmiliList
    {
        public long takhfifAdamKhesID { get; set; }
        public long? mashmoolTakhfif { get; set; }
        public long poosheshID { get; set; }

    }

    public class VasilehEzafiList
    {
        public long vasilehID { get; set; }
        public double arzesh { get; set; }
        public string sharh { get; set; }
        public int isFabric { get; set; }

    }
}
