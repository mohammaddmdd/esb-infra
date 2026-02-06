using Newtonsoft.Json;
using Mediator.Ex.Chakad.ChequeIssue.Models.InputRequestModels;

namespace Mediator.Ex.Chakad.ChequeIssue.Models.OutputRequestModels
{
    public class OutputReceiver : OutputUser
    {
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        internal static OutputReceiver Set(InputReceiver inputReceiver)
        {
            if (inputReceiver == null)
                return null;

            return new OutputReceiver
            {
                Name = inputReceiver.Name,
                IdCode = inputReceiver.IdCode,
                IdType = inputReceiver.IdType,
                ShahabId = inputReceiver.ShahabId
            };
        }
    }
}
