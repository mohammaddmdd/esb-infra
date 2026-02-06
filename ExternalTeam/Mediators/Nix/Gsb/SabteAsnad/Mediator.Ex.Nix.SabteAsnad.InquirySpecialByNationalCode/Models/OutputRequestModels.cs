using Mediator.Ex.Nix.SabteAsnad.InquirySpecialByNationalCode.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Nix.SabteAsnad.InquirySpecialByNationalCode.Models
{
    public class OutputRequest
    {
        [JsonProperty("param")]
        public ParamModel Param { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string userName, string password)
        {
            if (inputRequest is null || string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
                return null;

            return new OutputRequest()
            {
                Param = ParamModel.Create(inputRequest, userName, password)
            };
        }
    }
}
