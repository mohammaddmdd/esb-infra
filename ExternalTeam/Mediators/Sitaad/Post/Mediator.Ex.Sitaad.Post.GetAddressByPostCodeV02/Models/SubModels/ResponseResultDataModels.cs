
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Post.GetAddressByPostCodeV02.Models.SubModels
{
    public class ResponseResultData
    {
        [JsonProperty("TraceID")]
        public long? TraceID { get; set; }

        [JsonProperty("ErrorCode")]
        public long? ErrorCode { get; set; }

        [JsonProperty("Province")]
        public string Province { get; set; }

        [JsonProperty("TownShip")]
        public string TownShip { get; set; }

        [JsonProperty("Zone")]
        public string Zone { get; set; }

        [JsonProperty("Village")]
        public string Village { get; set; }

        [JsonProperty("LocalityType")]
        public string LocalityType { get; set; }

        [JsonProperty("LocalityName")]
        public string LocalityName { get; set; }

        [JsonProperty("LocalityCode")]
        public long? LocalityCode { get; set; }

        [JsonProperty("SubLocality")]
        public string SubLocality { get; set; }

        //[JsonProperty("MainAvenue")]
        //public string MainAvenue { get; set; }

        [JsonProperty("Street")]
        public string Street { get; set; }

        [JsonProperty("Street2")]
        public string Street2 { get; set; }

        [JsonProperty("HouseNumber")]
        public decimal? HouseNumber { get; set; }

        [JsonProperty("Floor")]
        public string Floor { get; set; }

        [JsonProperty("SideFloor")]
        public string SideFloor { get; set; }

        [JsonProperty("BuildingName")]
        public string BuildingName { get; set; }

        [JsonProperty("Description")]
        public string Description { get; set; }

        [JsonProperty("PostCode")]
        public string PostCode { get; set; }
    }

    public class SubResult
    {
        public long? TraceID { get; set; }
        public long? ErrorCode { get; set; }
        public string Province { get; set; }
        public string TownShip { get; set; }
        public string Zone { get; set; }
        public string Village { get; set; }
        public string LocalityType { get; set; }
        public string LocalityName { get; set; }
        public long? LocalityCode { get; set; }
        public string SubLocality { get; set; }
        //public string MainAvenue { get; set; }
        public string Street { get; set; }
        public string Street2 { get; set; }
        public decimal? HouseNumber { get; set; }
        public string Floor { get; set; }
        public string SideFloor { get; set; }
        public string BuildingName { get; set; }
        public string Description { get; set; }
        public string PostCode { get; set; }

        public static SubResult Set(ResponseResultData res)
        {
            if (res == null) return null;

            return new SubResult
            {
                BuildingName = res.BuildingName,
                LocalityCode = res.LocalityCode,
                LocalityName = res.LocalityName,
                LocalityType = res.LocalityType,
                SubLocality = res.SubLocality,
                Description = res.Description,
                HouseNumber = res.HouseNumber,
                //MainAvenue = res.MainAvenue,
                ErrorCode = res.ErrorCode,
                SideFloor = res.SideFloor,
                PostCode = res.PostCode,
                Province = res.Province,
                TownShip = res.TownShip,
                TraceID = res.TraceID,
                Village = res.Village,
                Street2 = res.Street2,
                Street = res.Street,
                Floor = res.Floor,
                Zone = res.Zone,
            };
        }
    }
}
