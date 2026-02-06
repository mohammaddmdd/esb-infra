using Mediator.Dgt.Pod.CorePlatform.ManageUnApplyVoucher.Helpers;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.ManageUnApplyVoucher.Models
{
    internal class OutputRequest
    {
        internal static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "invoiceId" , inputRequest.InvoiceId}
            };

            CommonHelper.AddOnNotNull(queryString, "voucherHash", inputRequest.VoucherHash);

            return queryString;
        }
    }
}