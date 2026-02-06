using Newtonsoft.Json;

namespace Mediator.Ex.Samat.RelationshipsV3.Models.SubModels
{
    #region response

    public class NodeResponse
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }

    #endregion

    #region Result

    public class NodeResult
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public static NodeResult Set(NodeResponse node)
        {
            if (node is null)
                return null;

            return new NodeResult
            {
                Id = node.Id,
                Name = node.Name
            };
        }
    }

    #endregion
}
