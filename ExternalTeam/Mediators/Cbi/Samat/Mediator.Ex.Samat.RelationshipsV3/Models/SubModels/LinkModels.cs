using Newtonsoft.Json;

namespace Mediator.Ex.Samat.RelationshipsV3.Models.SubModels
{

    #region response

    public class LinkResponse
    {
        [JsonProperty("source")]
        public string Source { get; set; }

        [JsonProperty("target")]
        public string Target { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }

    #endregion

    #region result

    public class LinkResult
    {
        public string Source { get; set; }

        public string Target { get; set; }

        public string Description { get; set; }

        public static LinkResult Set(LinkResponse link)
        {
            if (link is null)
                return null;

            return new LinkResult
            {
                Source = link.Source,
                Target = link.Target,
                Description = link.Description,
            };
        }
    }

    #endregion
}
