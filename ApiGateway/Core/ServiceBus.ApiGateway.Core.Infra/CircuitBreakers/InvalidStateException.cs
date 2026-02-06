namespace ServiceBus.ApiGateway.Core.Infra.CircuitBreakers
{
    public class InvalidStateException : System.Exception
    {
        public string CircuitId { get; private set; }
        public string StateInJsonFormat { get; private set; }
        public InvalidStateException(string circuitId, string stateInJsonFormat)
        {
            CircuitId = circuitId;
            StateInJsonFormat = stateInJsonFormat;
        }
    }
}
