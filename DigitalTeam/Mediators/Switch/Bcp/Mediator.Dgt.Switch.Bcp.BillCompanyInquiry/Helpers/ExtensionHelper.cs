using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Text.RegularExpressions;

namespace Mediator.Dgt.Switch.Bcp.BillCompanyInquiry.Helpers;

public static class ExtensionHelper
{
    public static string ToCorrectDateFormat(this string date, ILogger logger)
    {
        string result = null;
        if (string.IsNullOrWhiteSpace(date))
            return result;

        try
        {
            string year = date.Substring(0, 4);
            string month = date.Substring(4, 2);
            string day = date.Substring(6, 2);

            result = $"{year}/{month}/{day}";
        }
        catch (Exception ex)
        {
            logger.MediatorOutFlowCatch("Error_ToCorrectDateFormat", ex);
        }

        return result;
    }

    public static string ToCorrectTimeFormat(this string time, ILogger logger)
    {
        string result = null;
        if (string.IsNullOrWhiteSpace(time))
            return result;

        try
        {
            string hour = time.Substring(0, 2);
            string minute = time.Substring(2, 2);
            string second = time.Substring(4, 2);

            result = $"{hour}:{minute}:{second}";
        }
        catch (Exception ex)
        {
            logger.MediatorOutFlowCatch("Error_ToCorrectTimeFormat", ex);
        }

        return result;
    }

    public static string ReplaceRegex(this string data, string oldString, string newString, ILogger logger)
    {
        try
        {
            if (data != null)
            {
                Regex regex = new Regex(oldString);
                data = regex.Replace(data, newString);
            }
        }
        catch (Exception ex)
        {
            logger.MediatorInFlowCatch("Error_ReplaceRegex", ex);
        }

        return data;
    }
}