using Mediator.Ex.PodIpg.ApplyVoucher.Helpers;
using System.Collections.Generic;
namespace Mediator.Ex.PodIpg.ApplyVoucher.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> CreateRequest(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "invoiceId" , inputRequest.InvoiceId },
            };
            CommonHelper.CheckNotNull(queryString, "preview", inputRequest.Preview);
            CommonHelper.CheckNotNull(queryString, "voucherHash", inputRequest.VoucherHash);
            return queryString;
        }
    }
}
