using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.NotificationProfilesAdd.Models.InputRequestModels
{
    public class InputEventCategories
    {
        /// <summary>
        /// اطلاعات تماس کاربر
        /// </summary>
        public List<InputContactInfo> ContactInfo { get; set; }

        /// <summary>
        /// نام دسته بندی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Name { get; set; }

        /// <summary>
        /// فعال یا غیرفعال بودن دسته بندی
        /// </summary>
        public bool? BusinessActivation { get; set; }
    }
}
