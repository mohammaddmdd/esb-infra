using Mediator.Ex.Nix.Post.GetAddressByPostCodeV02.Shared;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Microsoft.Extensions.Logging;

namespace Mediator.Ex.Nix.Post.GetAddressByPostCodeV02.Helpers
{
    public static class CommonHelper
    {
        public static string GetConfig(DispatcherMessage dispatcherMessage, string configName)
        {
            if (dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue) && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else
                return dispatcherMessage.ApiOptions[configName];
        }
        public static bool IsSuccessResult(DispatcherMessage dispatcherMessage, int rscode)
        {
            var successRscodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessRscodes).SplitString(",").Select(int.Parse).ToList();
            return successRscodes.Exists(x => x.Equals(rscode));
        }
        public static TimeSpan ConvertExpTimePatternToTimeSpan(string expireTime, ILogger logger)
        {
            try
            {
                var items = expireTime.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                int year = 0, month = 0, week = 0, day = 0, hour = 0, minute = 0, second = 0, millisecond = 0;

                foreach (var item in items)
                {
                    if (item.EndsWith("y"))
                        year = item.Replace("y", "").ToSafeInt();
                    else if (item.EndsWith("M"))
                        month = item.Replace("M", "").ToSafeInt();
                    else if (item.EndsWith("W"))
                        week = item.Replace("W", "").ToSafeInt();
                    else if (item.EndsWith("d"))
                        day = item.Replace("d", "").ToSafeInt();
                    else if (item.EndsWith("H"))
                        hour = item.Replace("H", "").ToSafeInt();
                    else if (item.EndsWith("m"))
                        minute = item.Replace("m", "").ToSafeInt();
                    else if (item.EndsWith("ms"))
                        millisecond = item.Replace("ms", "").ToSafeInt();
                    else if (item.EndsWith("s"))
                        second = item.Replace("s", "").ToSafeInt();
                    else
                        throw new MediatorException("IncorrectExpTimePattern", (int)RsCodeType.WrongInputParameters, new List<ErrorItemWithValue>()
                        {
                            new ErrorItemWithValue()
                            {
                                Code = (int)RsCodeType.InvalidValue,
                                ParamName = "ExpireTime",
                                ParamPath = "Headers",
                                Values = new List<object>() { expireTime }
                            }
                        });
                }

                return new TimeSpan((year * 365) + (month * 30) + (week * 7) + day, hour, minute, second, millisecond);
            }
            catch (Exception ex)
            {
                logger.LogWarning("ConvertExpTimePatternToTimeSpanExc", ex);
                throw;
            }
        }
    }
}
