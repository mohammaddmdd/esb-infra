using Mediator.Dgt.ModernBanking.VBank.InquiryInvoiceDepositBroker.Helpers;
using Mediator.Dgt.ModernBanking.VBank.InquiryInvoiceDepositBroker.Models.InputRequestModels;
using Mediator.Dgt.ModernBanking.VBank.InquiryInvoiceDepositBroker.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Mediator.Dgt.ModernBanking.VBank.InquiryInvoiceDepositBroker.Models.OutputRequestModels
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
                FromDateTime = data.FromDateTime.ConvertPersianToGregorianDate(ConstVariables.PersianDateMillisecondPrecision, ConstVariables.UniversalDateFormat, logger),
                ToDateTime = data.ToDateTime.ConvertPersianToGregorianDate(ConstVariables.PersianDateMillisecondPrecision, ConstVariables.UniversalDateFormat, logger)
            };
        }
    }
}