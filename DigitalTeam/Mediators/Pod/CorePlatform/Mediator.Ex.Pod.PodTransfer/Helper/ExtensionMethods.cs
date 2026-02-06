using Mediator.Ex.Pod.PodTransfer.Models.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace Mediator.Ex.Pod.PodTransfer.Helper
{
    public static class ExtensionMethods
    {


        public static string ToSafeStringDateTimeWithoutDefault(this long? diffMiliseconds)
        {
            string result = string.Empty;

            try
            {
                if (!(diffMiliseconds == null || diffMiliseconds == 0))
                {
                    DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
                    dateTime = dateTime.AddMilliseconds(diffMiliseconds.Value).ToLocalTime();
                    result = dateTime.ToString(SharedVariables.OutputDateTimeFormat, CultureInfo.InvariantCulture);
                }
                else
                {
                    result = null;
                }
            }
            catch (Exception ex)
            {
                result = null;
            }
            return result;
        }
        public static DateTime? ToSafeDateTime(this long? diffMiliseconds)
        {
            DateTime? result = null;
            try
            {
                if (!(diffMiliseconds == null || diffMiliseconds == 0))
                {
                    DateTime resultDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
                    resultDateTime = resultDateTime.AddMilliseconds(diffMiliseconds.Value).ToLocalTime();
                    result = resultDateTime;
                }
                else
                {
                    result = null;
                }
            }
            catch (Exception)
            {
                result = null;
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
                {
                    return result;
                }

                return ToolCodeTypes.None;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("Error_CalculateToolCodeType", ex);
                return ToolCodeTypes.None;
            }
        }
    }
}
