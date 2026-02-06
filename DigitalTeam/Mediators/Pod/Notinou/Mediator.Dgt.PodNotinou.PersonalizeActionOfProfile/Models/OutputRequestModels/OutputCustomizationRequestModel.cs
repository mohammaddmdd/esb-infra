using Mediator.Dgt.PodNotinou.PersonalizeActionOfProfile.Helpers;
using Mediator.Dgt.PodNotinou.PersonalizeActionOfProfile.Models.InputRequestModels;
using Mediator.Dgt.PodNotinou.PersonalizeActionOfProfile.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.PersonalizeActionOfProfile.Models.OutputRequestModels
{
    internal class OutputCustomizationRequest
    {
        [JsonProperty("price", NullValueHandling = NullValueHandling.Ignore)]
        public long? Price { get; set; }

        [JsonProperty("template", NullValueHandling = NullValueHandling.Ignore)]
        public string Template { get; set; }

        [JsonProperty("title", NullValueHandling = NullValueHandling.Ignore)]
        public string Title { get; set; }

        [JsonProperty("extraTemplateId", NullValueHandling = NullValueHandling.Ignore)]
        public long? ExtraTemplateId { get; set; }

        [JsonProperty("sendingSmsExpirationDate", NullValueHandling = NullValueHandling.Ignore)]
        public string SendingSmsExpirationDate { get; set; }

        public static OutputCustomizationRequest Create(InputCustomizationRequest data, ILogger logger)
        {
            if (data == null)
                return null;

            return new OutputCustomizationRequest
            {
                Price = data.Price,
                Template = data.Template,
                Title = data.Title,
                ExtraTemplateId = data.ExtraTemplateId,
                SendingSmsExpirationDate = data.SendingSmsExpirationDate?.ConvertPersianToGregorianDate(ConstVariables.PersianDateInputFormat, ConstVariables.GregorianDateOutputFormat, logger)
            };
        }
    }
}
