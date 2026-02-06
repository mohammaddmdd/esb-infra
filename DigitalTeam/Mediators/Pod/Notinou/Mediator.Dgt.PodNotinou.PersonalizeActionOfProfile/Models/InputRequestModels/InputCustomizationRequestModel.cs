using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.PodNotinou.PersonalizeActionOfProfile.Models.InputRequestModels
{
    internal class InputCustomizationRequest
    {
        /// <summary>
        /// قیمت
        /// </summary>
        public long? Price { get; set; }

        /// <summary>
        /// متن پیام منتسب به اکشن
        /// </summary>
        public string Template { get; set; }

        /// <summary>
        /// عنوان منتسب به اکشن
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// شناسه قالب اضافی تعریف شده برای اکشن
        /// </summary>
        public long? ExtraTemplateId { get; set; }

        /// <summary>
        /// تاریخ انقضا پیامک
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "pdatetime(yyyy/MM/dd)=>1194;")]
        public string SendingSmsExpirationDate { get; set; }
    }
}
