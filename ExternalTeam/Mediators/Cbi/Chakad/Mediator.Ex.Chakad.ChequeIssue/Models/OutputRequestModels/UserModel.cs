using Newtonsoft.Json;
using Mediator.Ex.Chakad.ChequeIssue.Models.InputRequestModels;

namespace Mediator.Ex.Chakad.ChequeIssue.Models.OutputRequestModels
{
    public class OutputUser
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }

        internal static OutputUser Set(InputUser inputUser)
        {
            if (inputUser == null)
                return null;

            return new OutputUser
            {
                Name = inputUser.Name,
                IdCode = inputUser.IdCode,
                IdType = inputUser.IdType
            };
        }
    }
}
