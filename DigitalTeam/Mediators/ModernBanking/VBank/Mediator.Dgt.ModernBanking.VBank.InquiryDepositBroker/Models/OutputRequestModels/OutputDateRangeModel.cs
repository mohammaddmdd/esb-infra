using Mediator.Dgt.ModernBanking.VBank.InquiryDepositBroker.Helpers;
using Mediator.Dgt.ModernBanking.VBank.InquiryDepositBroker.Models.InputRequestModels;
using Mediator.Dgt.ModernBanking.VBank.InquiryDepositBroker.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Mediator.Dgt.ModernBanking.VBank.InquiryDepositBroker.Models.OutputRequestModels
{
    public class OutputDateRange
    {
        [JsonProperty("dateTimeFrom")]
        public string FromDateTime { get; set; }

        [JsonProperty("dateTimeTo")]
        public string ToDateTime { get; set; }

        public static OutputDateRange Create(InputDateRange data, ILogger logger)
        {
            if (data == null)
                return null;

            return new OutputDateRange
            {
                FromDateTime = !string.IsNullOrWhiteSpace(data.FromDateTime)
                ? data.FromDateTime.ConvertPersianToGregorianDate(ConstVariables.PersianDateMillisecondPrecision, ConstVariables.UniversalDateFormat, logger)
                : null,

                ToDateTime = !string.IsNullOrWhiteSpace(data.ToDateTime)
                ? data.ToDateTime.ConvertPersianToGregorianDate(ConstVariables.PersianDateMillisecondPrecision, ConstVariables.UniversalDateFormat, logger)
                : null
            };
        }
    }
}
