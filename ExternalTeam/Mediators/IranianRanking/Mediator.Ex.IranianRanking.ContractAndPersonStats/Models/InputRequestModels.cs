using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.ContractAndPersonStats.Models
{
    public class InputRequest
    {
        /// <summary>
        ///  آفست رکورد برای صفحه		
        /// </summary>
        [JsonProperty(Required = Required.Always)]        
        public int Page { get; set; }

        /// <summary>
        /// تعداد رکورد صفحه		
        /// </summary>
        [JsonProperty(Required = Required.Always)]        
        public int PageSize { get; set; }        
    }
}
