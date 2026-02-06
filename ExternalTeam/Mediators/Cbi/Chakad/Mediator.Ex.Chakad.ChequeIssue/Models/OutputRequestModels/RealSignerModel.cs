using Newtonsoft.Json;
using Mediator.Ex.Chakad.ChequeIssue.Models.InputRequestModels;

namespace Mediator.Ex.Chakad.ChequeIssue.Models.OutputRequestModels
{
    public class OutputRealSigner : OutputUser
    {
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        internal static OutputRealSigner Set(InputRealSigner inputRealSigner)
        {
            if (inputRealSigner == null)
                return null;

            return new OutputRealSigner
            {
                Name = inputRealSigner.Name,
                IdCode = inputRealSigner.IdCode,
                IdType = inputRealSigner.IdType,
                ShahabId = inputRealSigner.ShahabId
            };
        }
    }
}
