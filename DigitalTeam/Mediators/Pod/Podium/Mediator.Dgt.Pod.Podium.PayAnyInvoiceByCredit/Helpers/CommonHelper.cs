using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.Podium.PayAnyInvoiceByCredit.Helpers
{
    public class CommonHelper
    {
        public static void CheckNotNull(List<KeyValuePair<string, string>> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrWhiteSpace(data))
                dictionary.Add(new KeyValuePair<string, string>(propertyName, data));
        }

        public static void CheckNotNull(List<KeyValuePair<string, string>> dictionary, string propertyName, bool? data)
        {
            if (data != null)
                dictionary.Add(new KeyValuePair<string, string>(propertyName, data.ToSafeString()));
        }

        public static void CheckNotNull(List<KeyValuePair<string, string>> dictionary, string propertyName, List<string> data)
        {
            if (data != null && data.Any())
                foreach (var item in data)
                    CheckNotNull(dictionary, propertyName, item);
        }
    }
}
