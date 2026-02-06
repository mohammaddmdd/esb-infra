using Apache.NMS;

namespace ServiceBus.ApiGateway.BTM.Tests.Unit
{
    internal class FakeDestination : IDestination
    {
        public DestinationType DestinationType { get; set; }

        public bool IsTopic { get; set; }

        public bool IsQueue { get; set; }

        public bool IsTemporary { get; set; }

        public void Dispose()
        {

        }
    }
}

