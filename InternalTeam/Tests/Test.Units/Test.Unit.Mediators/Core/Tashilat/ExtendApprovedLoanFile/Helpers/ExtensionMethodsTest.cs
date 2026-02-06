using Mediator.In.Core.ExtendApprovedLoanFile.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.Tashilat.ExtendApprovedLoanFile.Helpers
{
    internal static class ExtensionMethodsTest
    {
        internal static void CheckPersianDateFormat(this List<string> persianDates, string persianDateFormat, out List<ErrorItem> errorList)
        {
            errorList = new List<ErrorItem>();
            var rsCode = RsCodeResource.InvalidValue.ToSafeInt();
            var switchParamRegex = new Regex("\\(.*\\)");
            Match match;

            for (int i = 0; i < persianDates.Count; i++)
            {

                string date = persianDates[i];
                var errorDescription = $"فرمت {ConstVariables.PropertyPeriodDate}[{i}] صحیح نمی باشد";

                match = switchParamRegex.Match(persianDateFormat);

                if (!PersianDateTimeHelper.TryParse(date, out _))
                {
                    errorList.Add(new ErrorItemWithValue { Code = rsCode, Desc = errorDescription, Values = date == null ? null : new List<object> { date }, ParamName = ConstVariables.PropertyPeriodDate , ParamPath = $"{ConstVariables.PropertyPeriodDate}[{i}]" });

                    continue;
                }

                var pdatetimeFormat = match.Groups[0].ToSafeString()
                    .Replace(")", "")
                    .Replace("(", "");

                if (!string.IsNullOrWhiteSpace(pdatetimeFormat))
                {
                    if (pdatetimeFormat.Length != date.Length)
                    {
                        errorList.Add(new ErrorItemWithValue { Code = rsCode, Desc = errorDescription, Values = date == null ? null : new List<object> { date }, ParamName = ConstVariables.PropertyPeriodDate , ParamPath = $"{ConstVariables.PropertyPeriodDate}[{i}]" });

                        continue;
                    }

                    var inputDate = date;


                    if (pdatetimeFormat.Length != inputDate.Length ||
                        pdatetimeFormat.Split('/').Length != inputDate.Split('/').Length ||
                        pdatetimeFormat.Split('-').Length != inputDate.Split('-').Length ||
                        pdatetimeFormat.Split(':').Length != inputDate.Split(':').Length)
                    {
                        errorList.Add(new ErrorItemWithValue { Code = rsCode, Desc = errorDescription, Values = date == null ? null : new List<object> { date }, ParamName = ConstVariables.PropertyPeriodDate , ParamPath = $"{ConstVariables.PropertyPeriodDate}[{i}]" });

                        continue;
                    }

                    pdatetimeFormat = pdatetimeFormat
                        .Replace("\\", "|")
                        .Replace("/", "|")
                        .Replace("-", "|")
                        .Replace(":", "|")
                        .Replace(".", "|");

                    inputDate = inputDate
                        .Replace("\\", "|")
                        .Replace("/", "|")
                        .Replace("-", "|")
                        .Replace(":", "|")
                        .Replace(".", "|");

                    var pdatetimeFormatArr = pdatetimeFormat.Split('|');
                    var inputDateArr = inputDate.Split('|');


                    if (pdatetimeFormatArr.Length != inputDateArr.Length ||
                        pdatetimeFormatArr.Where((t, j) => t.Length != inputDateArr[j].Length).Any())
                        errorList.Add(new ErrorItemWithValue { Code = rsCode, Desc = errorDescription, Values = date == null ? null : new List<object> { date } });
                }
            }
        }
    }
}
