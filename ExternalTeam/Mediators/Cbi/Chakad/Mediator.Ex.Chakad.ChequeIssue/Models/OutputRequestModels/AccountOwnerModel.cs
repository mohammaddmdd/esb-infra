using Newtonsoft.Json;
using Mediator.Ex.Chakad.ChequeIssue.Models.InputRequestModels;

namespace Mediator.Ex.Chakad.ChequeIssue.Models.OutputRequestModels
{
    public class OutputAccountOwner : OutputUser
    {
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        internal static OutputAccountOwner Set(InputAccountOwner inputAccountOwner)
        {
            if (inputAccountOwner == null)
                return null;

            return new OutputAccountOwner
            {
                Name = inputAccountOwner.Name,
                IdCode = inputAccountOwner.IdCode,
                IdType = inputAccountOwner.IdType,
                ShahabId = inputAccountOwner.ShahabId
            };
        }
    }
}
