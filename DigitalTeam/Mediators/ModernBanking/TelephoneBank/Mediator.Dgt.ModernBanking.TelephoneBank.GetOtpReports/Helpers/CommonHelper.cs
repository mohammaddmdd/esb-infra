using System.Collections.Generic;

namespace Mediator.Dgt.ModernBanking.TelephoneBank.GetOtpReports.Helpers
{
    internal class CommonHelper
    {
        public static void AddOnNotNull(Dictionary<string, string> dictionary, string propertyName, string data)
        {
            if (data != null)
                dictionary.Add(propertyName, data);
        }

        public static void AddOnNotNull(Dictionary<string, string> dictionary, string propertyName, int? data)
        {
            if (data != null)
                dictionary.Add(propertyName, data.ToString());
        }
    }
}
