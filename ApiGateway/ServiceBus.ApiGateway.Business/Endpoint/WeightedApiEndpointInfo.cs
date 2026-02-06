using ServiceBus.ApiGateway.Core.Business.Endpoint;

namespace ServiceBus.ApiGateway.Business.Endpoint
{
    public class WeightedModuleEndpointInfo : ModuleEndpointInfo
    {
        public int Weight { set; get; }
        private int count;

        public WeightedModuleEndpointInfo(int weight, string url, int moduleEndpoinId)
        {
            Weight = weight;
            count = weight;
            Url = url;
            ModuleEndpointId = moduleEndpoinId;
        }

        public void Use()
        {
            count--;
        }

        public bool UseThisEndpointAgain()
        {
            if (count > 0)
            {
                return true;
            }
            count = Weight;
            return false;
        }
    }
}