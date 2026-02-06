using System.ComponentModel;

namespace Mediator.Siagh.Proxy.Models
{
    public class InputRequestModels
    {
        public string encryptedKey { get; set; }

        public string encryptedSignedMessage { get; set; }
    }

    public class UnblockInputRequest
    {
        [Description("کد مرجع درخواست کننده")]
        public string Organization { get; set; }

        [Description("شماره نامه مسدودی")]
        public string BlockLetterNumber { get; set; }

        [Description("شماره حساب بصورت شبا")]
        public string AccountNumber { get; set; }
    }
}
