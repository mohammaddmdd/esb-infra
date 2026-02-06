using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Extensions
{
    public static class CommonExtension
    {
        public static string SeparateDigit(this string inputData)
        {
            if (string.IsNullOrEmpty(inputData)) return inputData;

            var digits = new string(inputData.TakeWhile(Char.IsDigit).ToArray());
            return digits;
        }

        public static string RplaceSpecialChar(this string str)
        {
            try
            {
                if (string.IsNullOrEmpty(str)) return str;

                var rejexs = new Dictionary<string, string> { { @"[\n]", " " }, { @"[\r]", " " }, { @"[\t]", " " } };
                foreach (var item in rejexs)
                    str = Regex.Replace(str, item.Key, item.Value);

                return str;
            }
            catch (Exception ex)
            {
                return str;
            }
        }
    }
}
