using System.Linq;
using System.Collections.Generic;

namespace Mediator.Ex.Mana.AllowedToEnrollCard.Models.SubModels
{
    public class ResultData
    {
        public string Trace { get; set; }

        public int? AllowedResult { get; set; }

        public List<CardInfoResultData> CardInfo { get; set; }

        internal static ResultData Set(SuccessedResponse response)
        {
            if (response?.SuccessResult is null)
                return null;

            return new ResultData
            {
                Trace = response.SuccessResult.Trace,
                AllowedResult = response.SuccessResult.AllowedResult,
                CardInfo = response.SuccessResult.CardInfo != null && response.SuccessResult.CardInfo.Any() ? response.SuccessResult.CardInfo.Select(CardInfoResultData.Set).ToList() : null
            };
        }
    }
}
