
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Samt.BaseLicenseInquiry.Models.SubModels
{
    #region Response
    public class Senf
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("senf_code")]
        public string SenfCode { get; set; }

        [JsonProperty("postal_code")]
        public string PostalCode { get; set; }

        [JsonProperty("address")]
        public string Address { get; set; }

        [JsonProperty("website")]
        public string Website { get; set; }

        [JsonProperty("plaque")]
        public string Plaque { get; set; }

        [JsonProperty("blue_plaque")]
        public string BluePlaque { get; set; }

        [JsonProperty("device_type")]
        public string DeviceType { get; set; }

        [JsonProperty("production_year")]
        public string ProductionYear { get; set; }

        [JsonProperty("chassis_number")]
        public string ChassisNumber { get; set; }

        [JsonProperty("motor_number")]
        public string MotorNumber { get; set; }

        [JsonProperty("vin")]
        public string Vin { get; set; }

        [JsonProperty("plaque_type")]
        public string PlaqueType { get; set; }

        [JsonProperty("plaque_number")]
        public string PlaqueNumber { get; set; }

        [JsonProperty("city")]
        public City City { get; set; }

        [JsonProperty("state")]
        public SenfState State { get; set; }


        [JsonProperty("fuel_type")]
        public string FuelType { get; set; }
    }
    #endregion
    public class SenfResult
    {
        public string Title { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public string SenfCode { get; set; }

        public string PostalCode { get; set; }

        public string Address { get; set; }

        public string Website { get; set; }

        public string Plaque { get; set; }

        public string BluePlaque { get; set; }

        public string DeviceType { get; set; }

        public string ProductionYear { get; set; }

        public string ChassisNumber { get; set; }

        public string MotorNumber { get; set; }

        public string Vin { get; set; }

        public string PlaqueType { get; set; }

        public string PlaqueNumber { get; set; }

        public CityResult City { get; set; }

        public SenfStateResult State { get; set; }

        public string FuelType { get; set; }

        public static SenfResult Create(Senf senf)
        {
            if (senf is null)
                return null;

            return new SenfResult
            {
                Title= senf.Title,
                SenfCode = senf.SenfCode,
                Address= senf.Address,
                State= SenfStateResult.Create(senf.State),
                BluePlaque= senf.BluePlaque,
                ChassisNumber= senf.ChassisNumber,
                MotorNumber= senf.MotorNumber,
                Vin= senf.Vin,
                DeviceType= senf.DeviceType,
                City = CityResult.Create(senf.City),
                Email= senf.Email,  
                FuelType= senf.FuelType,
                Phone = senf.Phone,
                PlaqueNumber= senf.PlaqueNumber,
                PlaqueType= senf.PlaqueType,
                Plaque = senf.Plaque,
                PostalCode= senf.PostalCode,
                ProductionYear= senf.ProductionYear,
                Website= senf.Website,
                
            };
        }
    }
}
