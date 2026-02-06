using ServiceBus.Exceptions;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface ICustomerExceptionFactory
    {
        InvalidDeleteEntityException InvalidCustomerDelete(int customerId);
        EntityNotFoundException CustomerNotFound(int customerId);
    }
}