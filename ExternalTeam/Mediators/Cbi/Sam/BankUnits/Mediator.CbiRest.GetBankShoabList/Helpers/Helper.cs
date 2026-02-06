using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.CbiRest.GetBankShoabList.Helpers
{
    public static class Helper
    {
        public static string CheckEmptyString(this string input)
        {
            return ((string.IsNullOrWhiteSpace(input) || input == "-" || input.ToUpperInvariant() == "NULL"))
            ? string.Empty
            : input.Trim();
        }
    }
}
