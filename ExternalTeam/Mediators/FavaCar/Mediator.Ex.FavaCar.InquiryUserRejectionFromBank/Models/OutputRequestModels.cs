using System.Collections.Generic;
using Mediator.Ex.FavaCar.InquiryUserRejectionFromBank.Shares;

namespace Mediator.Ex.FavaCar.InquiryUserRejectionFromBank.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest is null) return null;

            var output = new Dictionary<string, string>();

            if (!string.IsNullOrWhiteSpace(inputRequest.NationalCode))
                output.Add($"{MediatorConst.NationalCode}", inputRequest.NationalCode);

            return output;
        }
    }
}
