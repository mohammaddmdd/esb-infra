using Newtonsoft.Json;

namespace Mediator.Ex.Chakad.InquiryChequeInfo.Models.SubModels
{
    public class HolderResponse
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int? IdType { get; set; }
    }

    public class HolderResult
    {        
        public string Name { get; set; }     

        public string IdCode { get; set; }
        
        public int? IdType { get; set; }

        public static HolderResult Set(HolderResponse holderResponse)
        {
            if(holderResponse==null) return null;

            return new HolderResult
            {
                Name = holderResponse.Name,
                IdCode = holderResponse.IdCode,
                IdType = holderResponse.IdType
            };
        }
    }
}
