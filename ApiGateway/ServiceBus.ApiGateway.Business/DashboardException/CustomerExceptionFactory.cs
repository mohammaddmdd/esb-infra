using Microsoft.Extensions.Localization;
using ServiceBus.ApiGateway.Business.Resources;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Exceptions;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public class CustomerExceptionFactory : ICustomerExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public CustomerExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }

        public InvalidDeleteEntityException InvalidCustomerDelete(int customerId)
        {
            return new InvalidDeleteEntityException(typeof(Customer), customerId.ToString());
        }

        public EntityNotFoundException CustomerNotFound(int customerId)
        {
            return new EntityNotFoundException(_stringLocalizer["CustomerNotFound", customerId.ToString()], typeof(Customer), customerId.ToString());
        }
    }
}