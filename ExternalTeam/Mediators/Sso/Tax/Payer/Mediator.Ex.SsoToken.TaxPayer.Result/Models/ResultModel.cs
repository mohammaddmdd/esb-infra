using ESBDescription = Mediator.Ex.SsoToken.TaxPayer.Result.Models.SubModels.Description;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.Ex.SsoToken.TaxPayer.Result.Models
{
    public class Result
    {
        [JsonProperty("token")]
        public string Token { get; set; }

        [JsonProperty("exp")]
        public double? ExpireIn { get; set; }

        [JsonProperty("st")]
        public long? Status { get; set; }

        [JsonProperty("dcs")]
        public List<ESBDescription> Description { get; set; }

        public static Result CreateSuccess(string token, double exp)
        {
            return new Result
            {
                Status = 1,
                Token = token,
                ExpireIn = exp,
                Description = new List<ESBDescription>()
            };
        }
        public static Result CreateUnsuccess(long messageId , string message)
        {
            return new Result
            {
                Status =  0,
                Token =  null,
                ExpireIn = null,
                Description = new List<ESBDescription> { ESBDescription.Set(message, messageId) }
            };
        }
    }


}
