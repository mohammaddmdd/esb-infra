using Mediator.In.Core.IssueDocForPasargadToPod.Order.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.IssueDocForPasargadToPod.Order.Helper
{
    public static class CommonHelper
    {
        public static string GetConfig(this DispatcherMessage dispatcherMessage, string configKey)
        {
            if (dispatcherMessage.StaticValues.TryGetValue(configKey, out var configValue) && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else
                return dispatcherMessage.ApiOptions[configKey];

        }

        internal static List<Detail> AddCoreDebtorMetaData(InputRequestModel inputRequest, IssueDocumentConfig config )
        {
            if (!inputRequest.SrcSystemMetaData.AnyNotNull())
            {
                return null; 
            }

            var metaData = new List<Detail>();

            if (inputRequest.SrcSystemMetaData.AnyNotNull())
            {


                foreach (var item in inputRequest.SrcSystemMetaData)
                {
                    if (!metaData.Exists(m => m.Key == item.Key ))
                    {
                        metaData.Add(item);
                    }
                    else if (metaData.Exists(m => m.Key == item.Key) && string.IsNullOrEmpty(metaData.FirstOrDefault(m=>m.Key == item.Key)?.Value))
                    {
                        metaData.FirstOrDefault(m => m.Key == item.Key).Value = item.Value; 
                    }
                }
            }
            return metaData;


        }
        internal static List<Detail> AddCoreCreditorMetaData(InputRequestModel inputRequest, IssueDocumentConfig config)
        {
            if (!inputRequest.DestSystemMetaData.AnyNotNull())
            {
                return null;
            }
            var metaData = new List<Detail>();

            if (inputRequest.DestSystemMetaData.AnyNotNull())
            {


                foreach (var item in inputRequest.DestSystemMetaData)
                {
                    if (!metaData.Exists(m => m.Key == item.Key))
                    {
                        metaData.Add(item);
                    }
                    else if (metaData.Exists(m => m.Key == item.Key) && string.IsNullOrEmpty(metaData.FirstOrDefault(m => m.Key == item.Key)?.Value))
                    {
                        metaData.FirstOrDefault(m => m.Key == item.Key).Value = item.Value;
                    }
                }
            }
            return metaData;

        }
    }
}
