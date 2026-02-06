using Mediator.Dgt.Pod.CorePlatform.CancelBlockCustomerAccount.Helpers;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.CancelBlockCustomerAccount.Models
{
    public class InputRequest
    {
        /// <summary>
        ///شماره نامه مسدودی
        /// </summary>
        public string LetterNumber { get; set; }

        /// <summary>
        ///شماره شبا
        /// </summary>
        public string Iban { get; set; }

        /// <summary>
        ///شناسه مسدودی
        /// </summary>
        public string BlockId { get; set; }

        /// <summary>
        ///کد دو رقمی سازمان مسدود کننده
        /// </summary>
        public int? LetterOrganization { get; set; }

        /// <summary>
        ///درگاه سرویس گیرنده
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "WhiteList(Pure,Siagh,Pod)=>1194")]
        public string Port { get; set; }

        /// <summary>
        ///شناسه تراکنش	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }

        /// <summary>
        /// کد پیگیری منحصر به فرد در سامانه بانک / موسسه اجرا کننده حکم
        /// </summary>
        public long? TrackingCode { get; set; }

        public void SetOutputIban(ILogger logger)
        {
            if (!string.IsNullOrWhiteSpace(Iban))
                Iban = Iban.RemoveIBansIR(logger);
        }
        internal void SetPortDefaultValue(string defaultPort)
        {
            if (string.IsNullOrWhiteSpace(Port))
                Port = defaultPort;
        }
    }
}
