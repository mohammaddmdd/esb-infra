using Mediator.Dgt.Pod.Medad.CreateContract.Helpers;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Medad.CreateContract.Models
{
    internal class OutputRequest
    {
        [JsonProperty("templateId", NullValueHandling = NullValueHandling.Ignore)]
        public long? TemplateId { get; set; }

        [JsonProperty("templateName", NullValueHandling = NullValueHandling.Ignore)]
        public string TemplateName { get; set; }

        [JsonProperty("customId", NullValueHandling = NullValueHandling.Ignore)]
        public string CustomId { get; set; }

        [JsonProperty("title", NullValueHandling = NullValueHandling.Ignore)]
        public string Title { get; set; }

        [JsonProperty("description", NullValueHandling = NullValueHandling.Ignore)]
        public string Description { get; set; }

        [JsonProperty("fields", NullValueHandling = NullValueHandling.Ignore)]
        public object ContractFields { get; set; }

        [JsonProperty("customType", NullValueHandling = NullValueHandling.Ignore)]
        public string CustomType { get; set; }

        [JsonProperty("validateAt", NullValueHandling = NullValueHandling.Ignore)]
        public long? ValidateTime { get; set; }

        public static OutputRequest Create(InputRequest data, ILogger logger)
        {
            if (data == null)
                return null;

            return new OutputRequest
            {
                TemplateId = data.TemplateId,
                CustomId = data.CustomId,
                Title = data.Title,
                Description = data.Description,
                ContractFields = data.ContractFields,
                CustomType = data.CustomType,
                TemplateName = data.TemplateName,
                ValidateTime = data.ValidateTime.ConvertPDateToGregorianDate(logger).ConvertDateTimeToMilliseconds(logger)
            };
        }
    }
}
