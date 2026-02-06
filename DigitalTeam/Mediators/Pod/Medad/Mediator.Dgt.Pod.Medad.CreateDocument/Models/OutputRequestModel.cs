using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Medad.CreateDocument.Models;

internal class OutputRequest
{
    [JsonProperty("title")]
    public string Title { get; set; }

    [JsonProperty("type")]
    public string Type { get; set; }

    [JsonProperty("categorySlug", NullValueHandling = NullValueHandling.Ignore)]
    public string CategorySlug { get; set; }

    [JsonProperty("description", NullValueHandling = NullValueHandling.Ignore)]
    public string Description { get; set; }

    [JsonProperty("fields", NullValueHandling = NullValueHandling.Ignore)]
    public Dictionary<string, object> Fields { get; set; }

    [JsonProperty("customId", NullValueHandling = NullValueHandling.Ignore)]
    public string CustomId { get; set; }

    [JsonProperty("templateName", NullValueHandling = NullValueHandling.Ignore)]
    public string TemplateName { get; set; }

    /// <summary>
    /// OutputModels : ResponseType => responseType ,Slug => slug, Title => title, Type => type, CategorySlug => categorySlug
    /// OutputModels : Description => description , Fields => fields , CustomId => customId , TemplateName => templateName , responseType => ApiOption
    /// </summary>
    public static OutputRequest Create(InputRequest data, ILogger logger)
    {
        if (data == null)
            return null;

        return new OutputRequest
        {
            CustomId = data.CustomId,
            Title = data.Title,
            Description = data.Description,
            Type = data.Type,
            CategorySlug = data.CategorySlug,
            Fields = data.Fields,
            TemplateName = data.TemplateName
        };
    }

    public static Dictionary<string, string> Create(string responseType)
    {
        return new Dictionary<string, string>
        {
            {
                "responseType", responseType
            }
        };
    }
}
