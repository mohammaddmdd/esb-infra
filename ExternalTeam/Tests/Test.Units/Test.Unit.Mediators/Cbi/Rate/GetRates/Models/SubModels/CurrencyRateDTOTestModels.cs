using Newtonsoft.Json;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Rate.GetRates.Models.SubModels
{
    public class ResponseCurrencyRateDTOTest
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

        public static ResponseCurrencyRateDTOTest Create()
        {
            return new ResponseCurrencyRateDTOTest { 
                AlphabeticCode = RandomGenerator.StringMaker.Get(),
                BuyRate = RandomGenerator.IntegerMaker.Get(),
                Coef = RandomGenerator.IntegerMaker.Get(),
                EqualityRate = RandomGenerator.DoubleMaker.Get(),
                FarsiName = RandomGenerator.StringMaker.Get(),
                IsBaseCurrency = RandomGenerator.BoolMaker.Get(),
                IsoCode = RandomGenerator.StringMaker.Get(),
                Name = RandomGenerator.StringMaker.Get(),
                NumericCode = RandomGenerator.StringMaker.Get(),
                Operation = RandomGenerator.StringMaker.Get(),
                PersianDate = RandomGenerator.StringMaker.Get(),
                SellRate = RandomGenerator.IntegerMaker.Get()
            };
        }
    }

    public class ResultDataCurrencyRateDTOTest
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

        public static ResultDataCurrencyRateDTOTest Set(ResponseCurrencyRateDTOTest rate)
        {
            if (rate == null) return null;

            return new ResultDataCurrencyRateDTOTest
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
