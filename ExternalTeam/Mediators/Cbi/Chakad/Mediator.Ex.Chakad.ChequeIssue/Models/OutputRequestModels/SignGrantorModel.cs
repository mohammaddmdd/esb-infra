using Newtonsoft.Json;
using Mediator.Ex.Chakad.ChequeIssue.Models.InputRequestModels;

namespace Mediator.Ex.Chakad.ChequeIssue.Models.OutputRequestModels
{
    public class OutputSignGrantor : OutputUser
    {
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        internal static OutputSignGrantor Set(InputSignGrantor inputSignGrantor)
        {
            if (inputSignGrantor == null)
                return null;

            return new OutputSignGrantor
            {
                Name = inputSignGrantor.Name,
                IdCode = inputSignGrantor.IdCode,
                IdType = inputSignGrantor.IdType,
                ShahabId = inputSignGrantor.ShahabId
            };
        }
    }
}
