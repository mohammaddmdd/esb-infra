namespace ServiceBus.ApiGateway.Core.Infra.CircuitBreakers
{
    public class CircuitIsOpenException : System.Exception
    {
        public string CircuitId { get; private set; }
        public CircuitIsOpenException(string circuitId)
        {
            CircuitId = circuitId;
        }
    }
}
