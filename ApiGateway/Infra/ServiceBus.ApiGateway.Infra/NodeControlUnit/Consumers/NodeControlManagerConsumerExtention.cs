using Apache.NMS;
using ServiceBus.ApiGateway.Infra.NodeControlUnit.Commands;
using ServiceBus.QueueProvider.Interfaces;
using SharedLibrary_Temp;
using System;

namespace ServiceBus.ApiGateway.Infra.NodeControlUnit;

public static class NodeControlManagerConsumerExtention
{
    public static void AddNodeControlManagerConsumer(this IActiveMqDynamicHandler activeMqDynamicHandler, NodeControlManager nodeControlManager)
    {
        if (!activeMqDynamicHandler.MessageConsumerListener.ContainsKey(nodeControlManager.GetNodeKey()))
            activeMqDynamicHandler.CreateConsumer(nodeControlManager.GetNodeKey(), delegate (IMessage message)
            {
                message.Acknowledge();
                try
                {
					if (message.Properties.Contains("IsHealthCheck") && message.Properties.GetBool("IsHealthCheck"))
					{
						return;
					}
					
					var messageTxt = message as ITextMessage;

					var model = messageTxt.Text.JsonDeserialize<NodeChangeStateCommand>();
                    if (!model.IsUpdateAppSetting)
                        nodeControlManager.UpdateProcessingLockState(model.ProcessingLocked);
                    else
                        nodeControlManager.UpdateInfraAppSettings();

                    //foreach (var item in model.Requests)
                    //    NodeControlManager.UpdateProcessingLockState(item.Key, item.Value.ProcessingLocked);
                }
                catch (Exception ex)
                {

                }
            });
    }
}
