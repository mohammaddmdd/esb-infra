using Newtonsoft.Json;

namespace Mediator.Ex.Nix.SabteAsnad.InquirySpecialByNationalCode.Models.SubModels
{
    public class ParamModel
    {
        [JsonProperty("UserName")]
        public string Username { get; set; }

        [JsonProperty("PassWord")]
        public string Password { get; set; }

        [JsonProperty("NationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("Date")]
        public string Date { get; set; }

        [JsonProperty("Name")]
        public string Name { get; set; }

        public static ParamModel Create(InputRequest inputRequest, string userName, string password)
        {
            if (inputRequest is null || string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
                return null;

            return new ParamModel()
            {
                Username = userName,
                Password = password,
                NationalCode = inputRequest.NationalCode,
                Date = inputRequest.Date,
                Name = inputRequest.Name,
            };
        }
    }
}
