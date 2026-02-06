using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Rate.GetRatesWithCbiCode.Models.SubModels
{
    public class GetRatesWithCbiCodeResultDataTest
    {
        public List<ResultDataNewCurrencyRateDTOTest> Rates { get; set; }

        public static GetRatesWithCbiCodeResultDataTest Set(List<ResultDataNewCurrencyRateDTOTest> rates)
        {
            if (rates == null) return null;

            return new GetRatesWithCbiCodeResultDataTest
            {
                Rates = rates
            };
        }
    }
}
