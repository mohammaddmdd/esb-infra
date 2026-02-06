using Mediator.In.CCA.PayDividend.Models.InputRequestModels;
using Newtonsoft.Json;

namespace Mediator.In.CCA.PayDividend.Models.OutputRequestModels
{
    public class OutputRequestDetail
    {
        [JsonProperty("uniqueId")]
        public string UniqueId { get; set; }

        [JsonProperty("firstName")]
        public string FirstName { get; set; }

        [JsonProperty("lastName")]
        public string LastName { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("amount")]
        public string Amount { get; set; }

        public static OutputRequestDetail Create(InputRequestDetail data)
        {
            if (data == null)
                return null;

            return new OutputRequestDetail()
            {
                Amount = data.Amount,
                Description = data.Description,
                FirstName = data.FirstName,
                LastName = data.LastName,
                UniqueId = data.UniqueId
            };
        }
    }
}