using Newtonsoft.Json;

namespace Mediator.Dgt.Erp.Hrm.GetPodFormPersonnelInformation.Models
{
    public class OutputRequest
    {
        [JsonProperty("hashCode")]
        public string HashCode { get; set; }

        /// <summary>
        /// OutputModels : HashCode => hashCode
        /// </summary>
        public static OutputRequest Create(InputRequest data)
        {
            if (data == null)
                return null;

            return new OutputRequest
            {
                HashCode = data.Id
            };
        }
    }
}
