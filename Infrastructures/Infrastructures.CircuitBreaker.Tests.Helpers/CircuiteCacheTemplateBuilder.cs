using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using System;

namespace Infrastructures.CircuitBreaker.Tests.Helpers
{
    public class CircuiteCacheTemplateBuilder
    {
        private string _id = "BillCharge/BillPaymentWithAccount";
        private string _borkenMediator = "Mediator.Erp.GetToken";
        private string _reporterNodeId = "SamadzadeganPc";
        private string _circuitHalfOpenState = "";
        private string _circuitClosedState = "{\"FailureCount\":2}";
        private string _circuitOpenState = "{\"Interval\":\"4022-08-29 12:31:41.7379217\"}";
        private DateTime _creationDateTime = DateTime.Now;
        private DateTime _lastUpdateDateTime = DateTime.Now;

        public CircuiteCacheTemplateBuilder WithId(string id)
        {
            _id = id;
            return this;
        }

        public CircuiteCacheTemplateBuilder WithBrokenMediator(string brokenMediator)
        {
            _borkenMediator = brokenMediator;
            return this;
        }

        public CircuiteCacheTemplateBuilder WithBrokenCircuitState(string circuitState)
        {
            _circuitHalfOpenState = circuitState;
            return this;
        }

        public CircuiteCacheTemplateBuilder WithCreationDateTime(DateTime creationDateTime)
        {
            _creationDateTime = creationDateTime;
            return this;
        }

        public CircuiteCacheTemplateBuilder WithLastUpdateDateTime(DateTime lastUpdateDateTime)
        {
            _lastUpdateDateTime = lastUpdateDateTime;
            return this;
        }

        public CircuiteCacheTemplate BuildInHalfOpenState()
        {
            return BuildWithState(_circuitHalfOpenState);
        }

        public CircuiteCacheTemplate BuildInOpenState()
        {
            return BuildWithState(_circuitOpenState);
        }

        public CircuiteCacheTemplate BuildInClosedState()
        {
            return BuildWithState(_circuitHalfOpenState);
        }

        public CircuiteCacheTemplate Build()
        {
            return BuildWithState(_circuitHalfOpenState);
        }

        private CircuiteCacheTemplate BuildWithState(string state)
        {
            return new CircuiteCacheTemplate
            {
                Id = _id,
                BrokenMediator = _borkenMediator,
                circuitBreakerStateChanger = CircuitBreakerStateChanger.Automated,
                CircuitState = state,
                CreationDateTime = _creationDateTime,
                LastUpdateDateTime = _lastUpdateDateTime,
                ReporterNodeId = _reporterNodeId
            };
        }
    }
}
