using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models.PodPayaTransfer.Helpers
{
    public static class ExtensionMethods
    {
        public static DateTime? ConvertPersianToGregorianDate(this string inputDate, string inputDateFormat, ILogger logger)
        {
            DateTime? result = null;

            if (string.IsNullOrWhiteSpace(inputDate))
                return result;

            try
            {
                result = DateTime.TryParseExact(inputDate, inputDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("Error_ConvertPersianToGregorianDate Contradiction PodPayaTransfer", ex);
            }

            return result;
        }

        public static ToolCodeTypes CalculateToolCodeType(this string toolCode, ILogger logger)
        {
            var toolCodeMap = new Dictionary<string, ToolCodeTypes>(StringComparer.OrdinalIgnoreCase)
            {
                { "TRANSFER_TOOL_PAYA", ToolCodeTypes.Paya },
                { "TRANSFER_TOOL_SATNA", ToolCodeTypes.Satna },
                { "TRANSFER_TOOL_DEPOSIT", ToolCodeTypes.Deposit },
                { "TRANSFER_TOOL_USERID", ToolCodeTypes.UserId },
                { "TRANSFER_TOOL_NATIONALCODE", ToolCodeTypes.NationalCode },
                { "TRANSFER_TOOL_POL", ToolCodeTypes.Pol }
            };

            try
            {
                if (toolCodeMap.TryGetValue(toolCode.ToUpper(), out ToolCodeTypes result))
                    return result;

                return ToolCodeTypes.None;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("Error_CalculateToolCodeType Contradiction PodPayaTransfer", ex);
                return ToolCodeTypes.None;
            }
        }
    }
}