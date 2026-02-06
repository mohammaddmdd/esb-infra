using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Infra.Utility
{
    public class CloudOptions
    {
        public Dictionary<string, Network> Networks { get; set; }


        public void Update(CloudOptions cloudOptions)
        {
            Networks = cloudOptions.Networks;
        }
    }

    public class Network
    {
        public string Address { get; set; }
        public int Netmask { get; set; }

        public override string ToString()
        {
            return $"{Address}/{Netmask}";
        }
    }
}
