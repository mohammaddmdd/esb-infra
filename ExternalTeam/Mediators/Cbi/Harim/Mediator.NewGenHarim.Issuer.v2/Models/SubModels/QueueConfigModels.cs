using Mediator.NewGenHarim.Issuer.v2.Helpers;
using Mediator.NewGenHarim.Issuer.v2.Shares;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.NewGenHarim.Issuer.v2.Models.SubModels
{
    public class QueueConfig
    {
        public string ConnectionUri { get; set; }
        public string WriteQueue { get; set; }
        public string ReadQueue { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string ConnectionName { get; set; }

        public static QueueConfig Create(DispatcherMessage dispatcherMessage)
        {
            return new QueueConfig
            {
                ConnectionUri = CommonHelper.GetConfig(dispatcherMessage, MediatorConfigConst.CmsConnectionUri),
                Password = CommonHelper.GetConfig(dispatcherMessage, MediatorConfigConst.CmsQueuePassword),
                ReadQueue = CommonHelper.GetConfig(dispatcherMessage, MediatorConfigConst.CmsReadQueue),
                Username = CommonHelper.GetConfig(dispatcherMessage, MediatorConfigConst.CmsQueueUsername),
                WriteQueue = CommonHelper.GetConfig(dispatcherMessage, MediatorConfigConst.CmsWriteQueue),
                ConnectionName = CommonHelper.GetConfig(dispatcherMessage, MediatorConfigConst.CmsConnectionName),
            };
        }

        public static QueueConfig CreatePod(DispatcherMessage dispatcherMessage)
        {
            return new QueueConfig
            {
                ConnectionUri = CommonHelper.GetConfig(dispatcherMessage, MediatorConfigConst.PodConnectionUri),
                Password = CommonHelper.GetConfig(dispatcherMessage, MediatorConfigConst.PodQueuePassword),
                ReadQueue = CommonHelper.GetConfig(dispatcherMessage, MediatorConfigConst.PodReadQueue),
                Username = CommonHelper.GetConfig(dispatcherMessage, MediatorConfigConst.PodQueueUsername),
                WriteQueue = CommonHelper.GetConfig(dispatcherMessage, MediatorConfigConst.PodWriteQueue),
                ConnectionName = CommonHelper.GetConfig(dispatcherMessage, MediatorConfigConst.PodConnectionName),
            };
        }
    }
}
