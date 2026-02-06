using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.SSO.EditTagCalendar.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// شناسه برچسب
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long TagId { get; set; }

        /// <summary>
        /// نام برچسب
        /// </summary>
        public string TagName { get; set; }

        /// <summary>
        /// رنگ برچسب
        /// </summary>
        public string Color { get; set; }
    }
}