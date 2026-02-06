using Mediator.Ex.FavaCar.GetUserRejecttionAdvocacyList.Shares;
using System.Collections.Generic;

namespace Mediator.Ex.FavaCar.GetUserRejecttionAdvocacyList.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest is null) return null;

            var output = new Dictionary<string, string>();

            if (!string.IsNullOrWhiteSpace(inputRequest.NationalCode))
                output.Add($"{MediatorConst.Nationalcode}", inputRequest.NationalCode);

            if (!string.IsNullOrWhiteSpace(inputRequest.DateTime))
                output.Add($"{MediatorConst.DateTime}", inputRequest.DateTime);

            if (!string.IsNullOrWhiteSpace(inputRequest.AccountNumber))
                output.Add($"{MediatorConst.AccountNumber}", inputRequest.AccountNumber);

            if (!string.IsNullOrWhiteSpace(inputRequest.ShabaNumber))
                output.Add($"{MediatorConst.ShabaNumber}", inputRequest.ShabaNumber);

            return output;
        }
    }
}
