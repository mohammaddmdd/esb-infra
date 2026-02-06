using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Rate.GetRates.Models.SubModels
{
    public class RateResult
    {
        public string AlphabeticCode { get; set; }

        public string IsoCode { get; set; }

        public string Name { get; set; }

        public string FarsiName { get; set; }

        public long? SellRate { get; set; }

        public long? BuyRate { get; set; }

        public long? Coef { get; set; }

        public decimal? EqualityRate { get; set; }

        public bool? IsBaseCurrency { get; set; }

        public string NumericCode { get; set; }

        public string Operation { get; set; }

        public string PersianDate { get; set; }

        public static RateResult Create(returnRates rate)
        {
            if (rate is null) return null;

            return new RateResult
            {
                AlphabeticCode = rate.alphabeticCode,
                BuyRate = rate.buy,
                FarsiName = rate.farsiName,
                IsoCode = rate.isoCode,
                Name = rate.name,
                SellRate = rate.sell,
                Coef = rate.coef.ToSafeLong(),
                EqualityRate = rate.equalityRate,
                IsBaseCurrency = rate.isBaseCurrency,
                NumericCode = rate.numericCode,
                Operation = rate.operation,
                PersianDate = rate.persianDate                
            };
        }
    }
}
