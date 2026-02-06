
namespace Mediator.Ex.Rate.GetRatesWithCbiCode.Models.SubModels
{
    public class RateResult
    {
        public string AlphabeticCode { get; set; }
        public string IsoCode { get; set; }
        public string CbiCode { get; set; }
        public string Name { get; set; }
        public string FarsiName { get; set; }
        public long? SellRate { get; set; }
        public long? BuyRate { get; set; }
        public static RateResult Create(returnRates rate)
        {
            if (rate is null) return null;

            return new RateResult
            {
                AlphabeticCode = rate.alphabeticCode,
                BuyRate = rate.buy,
                FarsiName = rate.farsiName,
                IsoCode = rate.isoCode,
                CbiCode = rate.cbiCode,
                Name = rate.name,
                SellRate = rate.sell,
            };
        }
    }
}
