using Newtonsoft.Json;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.DeleteProfileContacts.Models
{
    public class InputRequestTest
    {
        /// <summary>
        /// صاحب کسب و کار
        /// </summary>
        public bool? Owner { get; set; }

        /// <summary>
        /// شناسه اطلاعات ارتباطی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long ContactId { get; set; }
    }
}
