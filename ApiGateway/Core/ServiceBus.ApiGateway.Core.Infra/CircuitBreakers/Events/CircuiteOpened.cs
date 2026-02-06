using ServiceBus.ApiGateway.Infra.CircuitBreakers.Circuits;

namespace ServiceBus.ApiGateway.Core.Infra.CircuitBreakers.Events
{
    public class CircuiteOpened : CircuiteEvents
    {
        public bool IsStateOpenedByCircuitMonitoring { get; private set; } = false;
        public CircuiteOpened(ApiCircuitBreaker circuitBreaker)
            : base(circuitBreaker) { }

        //public CircuiteOpened(ApiCircuitBreaker circuitBreaker, bool stateOpenedByCircuitMonitoring)
        //    : base(circuitBreaker) 
        //{
        //    this.IsStateOpenedByCircuitMonitoring = stateOpenedByCircuitMonitoring;
        //}
    }
}
