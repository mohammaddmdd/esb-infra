using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Edgham.KosarBilan.Models
{
    public class ResultData
    {
        public List<BilanResult> Bilans { get; set; }
        public int? ErrorOccurredBank { get; set; }
        public string Uid { get; set; }

        internal static ResultData SetSuccess(ResponseModel response, int bankCode)
        {
            if (response == null)
                return null;

            return new ResultData
            {
                Bilans = response.Bilans == null || !response.Bilans.Any() ? null : response.Bilans.Select(b => BilanResult.Set(b, bankCode)).ToList(),
                Uid = response.Uid
            };
        }

        internal static ResultData SetFailed(string uid, int bankCode)
        {
            return new ResultData
            {
                ErrorOccurredBank = bankCode,
                Uid = uid
            };
        }
    }
}
