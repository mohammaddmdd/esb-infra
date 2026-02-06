using Microsoft.Extensions.Localization;
using ServiceBus.ApiGateway.Business.Resources;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public class CircuitBreakerExceptionFactory : ICircuitBreakerExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public CircuitBreakerExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }

        public EntityException CircuitbreakeStateChangeHistoryFailed(Exception ex)
        {
            return new EntityException("Receiving Data - CircuitbreakeStateChangeHistory.", _stringLocalizer["ReceivingData", ex.Message], typeof(CircuitbreakeStateChangeHistory));
        }
        public EntityException CurrentCircuitBreakerStateFailed(Exception ex)
        {
            return new EntityException("Receiving Data - CurrentCircuitBreakerState.", _stringLocalizer["ReceivingData", ex.Message], typeof(CurrentCircuitBreakerState));
        }

        public EntityException CloseCircuitManuallyFailed(string circuitId, Exception ex)
        {
            return new EntityException("Receiving Data - CloseCircuitManually.", ex.Message, null);
        }
    }
}
