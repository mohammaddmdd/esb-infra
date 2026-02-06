using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Test.Unit.Mediators.Pod.Tilin.PodPublicEntity.Builders
{
    public class ResponseStatusCodeBuilder
    {
        public void BuildPodnSuccessStatus(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
        }

        public void BuildPodFailedStatus(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
            dispatcherMessage.IsSuccessStatusCode = false;
        }
    }
}
