using System.Collections.Generic;
using System.Text;

namespace Mediator.Core.CreateToGrantLoan.Helpers
{
    public static class Generator
    {
        public static string AddOptionalTag(string periodIncomeAmount, string periodIncomeIndex, string incomeInstallmentCount, string incomeRate, string nonCashIncomeAmount)
        {
            var xmlRequest = new StringBuilder();
            if (!string.IsNullOrEmpty(periodIncomeAmount))
                xmlRequest.Append($@"<parameter key=""periodIncomeAmount"" value=""{periodIncomeAmount}""/>");
            if (!string.IsNullOrEmpty(periodIncomeIndex))
                xmlRequest.Append($@"<parameter key=""periodIncomeIndex"" value=""{periodIncomeIndex}""/>");
            if (!string.IsNullOrEmpty(incomeInstallmentCount))
                xmlRequest.Append($@"<parameter key=""incomeInstallmentCount"" value=""{incomeInstallmentCount}""/>");
            if (!string.IsNullOrEmpty(incomeRate))
                xmlRequest.Append($@"<parameter key=""incomeRate"" value=""{incomeRate}""/>");
            if (!string.IsNullOrEmpty(nonCashIncomeAmount))
                xmlRequest.Append($@"<parameter key=""nonCashIncomeAmount"" value=""{nonCashIncomeAmount}""/>");
            return xmlRequest.ToString();
        }
        public static string GetCoreCollectionFormat<T>(this List<T> values)
        {
            if (values != null)
            {
                return string.Join("#", values);
            }
            return "";
        }
    }
}