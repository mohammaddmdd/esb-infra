using System.Linq;
using System.Collections.Generic;

namespace Mediator.Ex.Rate.GetRatesWithCbiCode.Models.SubModels
{
    public class GetRatesWithCbiCodeResultData
    {
        public List<RateResult> Rates { get; set; }

        public static GetRatesWithCbiCodeResultData Set(@return response)
        {
            if (response == null || response.rates == null || !response.rates.Any())
                return null;

            return new GetRatesWithCbiCodeResultData
            {
                Rates = response.rates.Select(RateResult.Create).ToList()
            };
        }
    }
}
