using Newtonsoft.Json;
using System.ComponentModel;

namespace Mediator.Ex.Safteh.TokenV3.Models
{
    public class OutputRequest
    {
        [Description("نام کاربری عامل فراخوانی کننده سرویس")]
        [JsonProperty("username")]
        public string Username { get; set; }

        [Description("رمز عبور عامل فراخوانی کننده سرویس")]
        [JsonProperty("password")]
        public string Password { get; set; }

        internal static OutputRequest Set(string userName, string password)
        {
            return new OutputRequest
            {                
                Username = userName,
                Password = password
            };
        }
    }
}

