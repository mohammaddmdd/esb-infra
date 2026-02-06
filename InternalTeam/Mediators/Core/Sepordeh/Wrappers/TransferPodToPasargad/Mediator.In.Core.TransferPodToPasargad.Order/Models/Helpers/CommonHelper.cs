using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.TransferPodToPasargad.Order.Models.Helpers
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

        public static List<Detail> AddCoreDebtorMetaData(InputRequestModel inputRequest, bool useConfigMetadata = true )
        {
            if (!inputRequest.SrcSystemMetaData.AnyNotNull())
            {
                return null; 
            }

            var metaData = new List<Detail>();

            if (useConfigMetadata)
            {
                metaData.AddRange( new List<Detail>
                {
                    new Detail() { Key = "TrxTypeCode", Value = "00003" },
                    new Detail() { Key = "TrxCauseTypeCode", Value = inputRequest.DetailType },
                    new Detail() { Key = "TrxTerminalTypeCode", Value = inputRequest.TransactionChannel },
                    new Detail() { Key = "TrxTerminalId", Value = inputRequest.TrxTerminalId },
                    new Detail() { Key = "TrxTerminalIp", Value = inputRequest.TrxTerminalIp },
                    new Detail() { Key = "TrxNetworkTypeCode", Value = "BankBook" },
                    //metaData.Add(new Detail() { Key = "TrxNetworkAgentName", Value = "10003" });
                    //metaData.Add(new Detail() { Key = "TrxNetworkAgentId", Value = "10003" });
                    //metaData.Add(new Detail() { Key = "TrxNetworkReferenceNumber", Value = "10003" });
                    //metaData.Add(new Detail() { Key = "TrxNetworkSequenceCounter", Value = "10003" });
                    new Detail() { Key = "TrxChannel", Value = "BRANCH" }
                });


                metaData.Add(new Detail() { Key = "TrxSrcProductCode", Value = "DEPOSIT" });
                //metaData.Add(new Detail() { Key = "TrxSrcProductTypeCode", Value = "10003" });
                metaData.Add(new Detail() { Key = "TrxSrcProductId", Value = inputRequest.SrcAccountNumber });
                //metaData.Add(new Detail() { Key = "TrxSrcProductBankCode", Value = "10003" });
                //metaData.Add(new Detail() { Key = "TrxSrcOwnerName", Value = "10003" });
                //metaData.Add(new Detail() { Key = "TrxSrcOwnerId", Value = "10003" });
                //metaData.Add(new Detail() { Key = "TrxSrcOriginatorName", Value = "10003" });
                //metaData.Add(new Detail() { Key = "TrxSrcOriginatorId", Value = "10003" });
                metaData.Add(new Detail() { Key = "TrxSrcToolTypeCode", Value = "Draft" });
                //metaData.Add(new Detail() { Key = "TrxSrcToolId", Value = userId });
            }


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
        public static List<Detail> AddCoreCreditorMetaData(InputRequestModel inputRequest, TransferTypeMapping transitionalData, bool useConfigMetadata = true)
        {
            if (!inputRequest.DestSystemMetaData.AnyNotNull())
            {
                return null;
            }
            var metaData = new List<Detail>();
            if (useConfigMetadata)
            {
                metaData.AddRange(new List<Detail>() {
                    new Detail() { Key = "TrxTypeCode", Value = "00003" },
                    new Detail() { Key = "TrxCauseTypeCode", Value = inputRequest.DetailType },
                    new Detail() { Key = "TrxTerminalTypeCode", Value = inputRequest.TransactionChannel },
                    new Detail() { Key = "TrxTerminalId", Value = inputRequest.TrxTerminalId },
                    new Detail() { Key = "TrxTerminalIp", Value = inputRequest.TrxTerminalIp },
                    new Detail() { Key = "TrxNetworkTypeCode", Value = "BankBook" },
                    //metaData.Add(new Detail() { Key = "TrxNetworkAgentName", Value = "10003" });
                    //metaData.Add(new Detail() { Key = "TrxNetworkAgentId", Value = "10003" });
                    //metaData.Add(new Detail() { Key = "TrxNetworkReferenceNumber", Value = "10003" });
                    //metaData.Add(new Detail() { Key = "TrxNetworkSequenceCounter", Value = "10003" });
                    new Detail() { Key = "TrxChannel", Value = "BRANCH" },
                    new Detail() { Key = "TrxDestProductCode", Value = "BOX" },
                    //metaData.Add(new Detail() { Key = "TrxDestProductTypeCode", Value = "10003" });
                    //new Detail() { Key = "TrxDestProductId", Value = transitionalData.CoreTransitionalAccount },
                    //new Detail() { Key = "TrxDestProductBankCode", Value = dispatcherMessage.ApiOptions["BankId"] },
                    //metaData.Add(new Detail() { Key = "TrxDestReceiverName", Value = "10003" });
                    //metaData.Add(new Detail() { Key = "TrxDestReceiverId", Value = "10003" });
                    //metaData.Add(new Detail() { Key = "TrxDestBeneficiaryName", Value = "10003" });
                    //metaData.Add(new Detail() { Key = "TrxDestBeneficiaryId", Value = "10003" });
                    new Detail() { Key = "TrxDestToolTypeCode", Value = "BANK" },
                    //new Detail() { Key = "TrxDestToolId", Value = userId }
                });
            }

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
