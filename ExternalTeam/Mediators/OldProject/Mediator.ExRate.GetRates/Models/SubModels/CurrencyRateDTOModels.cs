using Newtonsoft.Json;

namespace Mediator.Ex.Rate.GetRatesOld.Models.SubModels
{
    public class ResponseCurrencyRateDTO
    {
        [JsonProperty("persianDate")]
        public string PersianDate { get; set; }

        [JsonProperty("alphabeticCode")]
        public string AlphabeticCode { get; set; }

        [JsonProperty("numericCode")]
        public string NumericCode { get; set; }

        [JsonProperty("isoCode")]
        public string IsoCode { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("farsiName")]
        public string FarsiName { get; set; }

        [JsonProperty("sellRate")]
        public int? SellRate { get; set; }

        [JsonProperty("coef")]
        public int? Coef { get; set; }

        [JsonProperty("buyRate")]
        public int? BuyRate { get; set; }

        [JsonProperty("isBaseCurrency")]
        public bool? IsBaseCurrency { get; set; }

        [JsonProperty("equalityRate")]
        public double? EqualityRate { get; set; }

        [JsonProperty("operation")]
        public string Operation { get; set; }
    }

    public class ResultDataCurrencyRateDTO
    {
        public string PersianDate { get; set; }
        public string AlphabeticCode { get; set; }
        public string NumericCode { get; set; }
        public string IsoCode { get; set; }
        public string Name { get; set; }
        public string FarsiName { get; set; }
        public int? SellRate { get; set; }
        public int? Coef { get; set; }
        public int? BuyRate { get; set; }
        public bool? IsBaseCurrency { get; set; }
        public double? EqualityRate { get; set; }
        public string Operation { get; set; }

        public static ResultDataCurrencyRateDTO Set(ResponseCurrencyRateDTO rate)
        {
            if (rate == null) return null;

            return new ResultDataCurrencyRateDTO
            {
                AlphabeticCode = rate.AlphabeticCode,
                BuyRate = rate.BuyRate,
                Coef = rate.Coef,
                EqualityRate = rate.EqualityRate,
                FarsiName = rate.FarsiName,
                IsBaseCurrency = rate.IsBaseCurrency,
                IsoCode = rate.IsoCode,
                Name = rate.Name,
                NumericCode = rate.NumericCode,
                Operation = rate.Operation,
                PersianDate = rate.PersianDate,
                SellRate = rate.SellRate,
            };
        }
    }
}
