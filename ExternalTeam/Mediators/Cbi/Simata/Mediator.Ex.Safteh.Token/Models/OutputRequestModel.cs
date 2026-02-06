using Newtonsoft.Json;
using System.ComponentModel;

namespace Mediator.Ex.Safteh.Token.Models
{
    public class OutputRequest
    {
        [Description("شناسه ترمینال عامل فراخوانی کننده سرویس")]
        [JsonProperty("terminalId")]
        public int TerminalId { get; set; }

        [Description("نام کاربری عامل فراخوانی کننده سرویس")]
        [JsonProperty("username")]
        public string Username { get; set; }

        [Description("رمز عبور عامل فراخوانی کننده سرویس")]
        [JsonProperty("password")]
        public string Password { get; set; }

        internal static OutputRequest Set(int terminalId, string userName, string password)
        {
            return new OutputRequest
            {
                TerminalId = terminalId,
                Username = userName,
                Password = password
            };
        }
    }
}
