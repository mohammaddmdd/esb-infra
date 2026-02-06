using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.ModernBanking.VBank.BalanceDepositBroker.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// شناسه یکتای درخواست
        /// </summary>
        public long? UniqueNumber { get; set; }

        /// <summary>
        /// شماره سپرده
        /// </summary>
        public string DepositNumber { get; set; }

        /// <summary>
        /// شماره شبا
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "IsIBAN=>1194")]
        public string Iban { get; set; }

        /// <summary>
        /// کد ملی
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194;")]
        public string NationalCode { get; set; }
    }
}
