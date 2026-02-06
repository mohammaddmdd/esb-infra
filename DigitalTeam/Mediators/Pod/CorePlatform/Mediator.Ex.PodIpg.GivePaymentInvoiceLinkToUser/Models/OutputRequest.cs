using Mediator.Ex.PodIpg.GivePaymentInvoiceLinkToUser.Helpers;
using Mediator.Ex.PodIpg.GivePaymentInvoiceLinkToUser.Shared;
using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.GivePaymentInvoiceLinkToUser.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> CreateRequest(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var dictionary = new Dictionary<string, string>()
            {
                { ConstVariables.QueryStringInvoiceId, inputRequest.InvoiceId },
                { ConstVariables.QueryStringUserId, inputRequest.UserId },
            };
            CommonHelper.CheckNotNull(dictionary, ConstVariables.QueryStringRedirectUri, inputRequest.RedirectUri);
            return dictionary;
        }
    }
}
