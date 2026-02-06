using Newtonsoft.Json;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Rate.GetRatesWithCbiCode.Models.SubModels
{
    public class ResponseNewCurrencyRateDTOTest
    {
        [JsonProperty("alphabeticCode")]
        public string AlphabeticCode { get; set; }

        [JsonProperty("isoCode")]
        public string IsoCode { get; set; }

        [JsonProperty("cbiCode")]
        public string CbiCode { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("farsiName")]
        public string FarsiName { get; set; }

        [JsonProperty("sellRate")]
        public int? SellRate { get; set; }

        [JsonProperty("buyRate")]
        public int? BuyRate { get; set; }

        public static ResponseNewCurrencyRateDTOTest Create()
        {
            return new ResponseNewCurrencyRateDTOTest
            {
                AlphabeticCode = RandomGenerator.StringMaker.Get(),
                BuyRate = RandomGenerator.IntegerMaker.Get(),
                FarsiName = RandomGenerator.StringMaker.Get(),
                IsoCode = RandomGenerator.StringMaker.Get(),
                Name = RandomGenerator.StringMaker.Get(),
                CbiCode = RandomGenerator.StringMaker.Get(),
                SellRate = RandomGenerator.IntegerMaker.Get(),
            };
        }
    }

    public class ResultDataNewCurrencyRateDTOTest
    {
        public string AlphabeticCode { get; set; }
        public string IsoCode { get; set; }
        public string CbiCode { get; set; }
        public string Name { get; set; }
        public string FarsiName { get; set; }
        public int? SellRate { get; set; }
        public int? BuyRate { get; set; }

        public static ResultDataNewCurrencyRateDTOTest Set(ResponseNewCurrencyRateDTOTest rate)
        {
            if (rate == null) return null;

            return new ResultDataNewCurrencyRateDTOTest
            {
                AlphabeticCode = rate.AlphabeticCode,
                BuyRate = rate.BuyRate,
                FarsiName = rate.FarsiName,
                IsoCode = rate.IsoCode,
                CbiCode = rate.CbiCode,
                Name = rate.Name,
                SellRate = rate.SellRate,
            };
        }
    }
}
