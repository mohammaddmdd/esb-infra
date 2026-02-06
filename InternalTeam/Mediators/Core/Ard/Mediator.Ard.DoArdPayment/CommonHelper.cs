using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Text;

namespace Mediator.Ard.DoArdPayment
{
    public class CommonHelper
    {
        public static string CheckKeys(DispatcherMessage dispatcherMessage, string apiOption, string systemMetaData, Dictionary<string, string>  mainSystemMetaItems, int keyIndex)
        {
            StringBuilder builder = new();

            var hasMandetory = dispatcherMessage.ApiOptions.TryGetValue(apiOption, out var sourceKeys);

            if (!hasMandetory)
            {
                return builder.ToString();
            }

            string[] sourceKeysList = sourceKeys.Split(',');
            foreach (var key in sourceKeysList)
            {
                
                bool hasKey = false;

                if (!string.IsNullOrEmpty(systemMetaData))
                {
                    var documentItemExtraValues = systemMetaData.Split(",");

                    foreach (var docItem in documentItemExtraValues)
                    {
                        var inputKey = docItem.Split(":").FirstOrDefault().Replace("'", "");
                        var inputValue = docItem.Split(":").LastOrDefault();
                         
                        if(inputKey.Trim() == "Main_Sys_Meta_Data")
                        {
                            break;
                        }

                        if (inputKey.Trim() == key.Trim() && !string.IsNullOrWhiteSpace(inputValue))
                        {
                            hasKey = true;
                            break;
                        }
                    }
                }
                
                if (mainSystemMetaItems != null)
                {
                    foreach (var item in mainSystemMetaItems)
                    {
                        if (item.Key.Replace("'", "") == key)
                        {
                            hasKey = true;
                            break;
                        }
                    }
                }

                if (!hasKey)
                    builder.Append(key).Append('-').Append(keyIndex).Append('#');
            }
            return builder.ToString();
        }

        public static void CheckMissedExtraInfos(DispatcherMessage dispatcherMessage, ILogger logger, StringBuilder systemMetaData, Dictionary<string, string> mainSystemMetaItems, string apiOption, int keyIndex)
        {
            string missedExtraInfos = CheckKeys(dispatcherMessage, apiOption, systemMetaData.ToString(), mainSystemMetaItems, keyIndex);
            if (!string.IsNullOrEmpty(missedExtraInfos))
            {
                logger.LogWarning($"DoArdPayment-MissedExtraInfos: {missedExtraInfos}");
            }
        }
    }
}
