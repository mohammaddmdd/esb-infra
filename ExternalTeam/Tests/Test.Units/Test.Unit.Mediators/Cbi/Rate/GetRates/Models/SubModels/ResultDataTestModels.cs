using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Rate.GetRates.Models.SubModels
{
    public class GetRatesResultDataTest
    {
        public List<ResultDataCurrencyRateDTOTest> Rates { get; set; }

        public static GetRatesResultDataTest Set(List<ResultDataCurrencyRateDTOTest> rates)
        {
            if (rates == null) return null;

            return new GetRatesResultDataTest
            {
                Rates = rates
            };
        }
    }
}
