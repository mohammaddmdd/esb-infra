using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Rate.GetRates.Models.SubModels
{
    public class GetRatesResultData
    {
        public List<RateResult> Rates { get; set; }

        public static GetRatesResultData Set(@return response)
        {
            if (response?.rates == null || !response.rates.Any())
                return null;

            return new GetRatesResultData
            {
                Rates = response.rates.Select(RateResult.Create).ToList()
            };
        }
    }
}
