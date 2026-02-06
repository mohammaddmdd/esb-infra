using Newtonsoft.Json;
using Mediator.Ex.Chakad.ChequeIssue.Models.InputRequestModels;

namespace Mediator.Ex.Chakad.ChequeIssue.Models.OutputRequestModels
{
    public class OutputGuarantor : OutputUser
    {
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        internal static OutputGuarantor Set(InputGuarantor inputGuarantor)
        {
            if (inputGuarantor == null)
                return null;

            return new OutputGuarantor
            {
                Name = inputGuarantor.Name,
                IdCode = inputGuarantor.IdCode,
                IdType = inputGuarantor.IdType,
                ShahabId = inputGuarantor.ShahabId
            };
        }
    }
}
