using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.SabtService.GetCompanyInfo.Models
{
    public class OutputRequest
    {
        [JsonProperty("accessno")]
        public string AccessNo { get; set; }

        [JsonProperty("username")]
        public string UserName { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string username, string password)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest()
            {
                AccessNo = inputRequest.AccessNo,
                UserName = username,
                Password = password
            };
        }
    }
}
