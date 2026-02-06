using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Rate.GetRatesOld.Models.SubModels
{
    public class GetRatesResultData
    {
        public List<ResultDataCurrencyRateDTO> Rates { get; set; }

        public static GetRatesResultData Set(Response response)
        {
            if (response?.Rates == null || !response.Rates.Any())
                return null;

            return new GetRatesResultData
            {
                Rates = response.Rates.Select(ResultDataCurrencyRateDTO.Set).ToList()
            };
        }
    }
}
