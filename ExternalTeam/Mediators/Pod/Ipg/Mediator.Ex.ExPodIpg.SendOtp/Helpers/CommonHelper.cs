using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.PodIpg.SendOtp.Helpers
{
    public static class CommonHelper
    {
        internal static void CheckNullString(List<KeyValuePair<string, string>> outputItems, string propertyName, string propertyValue)
        {
            if (!string.IsNullOrEmpty(propertyValue))
                outputItems.Add(new KeyValuePair<string, string>(propertyName, propertyValue));
        }
    }
}
