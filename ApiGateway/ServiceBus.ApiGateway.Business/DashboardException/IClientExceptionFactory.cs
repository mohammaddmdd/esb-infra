using ServiceBus.Exceptions;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface IClientExceptionFactory
    {
        EntityException ClientNotBelongToCustomer(int wrongId, int customerId);
        EntityNotFoundException ClientNotFound(int clientId);
        InvalidDeleteEntityException InvalidClientDelete(string clientName, int clientId);
        EntityException DuplicateApiKey(string apiKey);
        EntityNotFoundException ClientIpNotFound(int clientIpId);
        EntityException DuplicateIpAddress(string ipAddress);
        EntityException InvalidIpActiveDateTime(string ipAddress);
        EntityException InvalidValue(string value);
        EntityNotFoundException ClientAccountNotFound(int clientAccountId);
        EntityException DuplicateAccountNo(string accountNo);
        EntityException DuplicateCIFAuthPassword(string CIFAuthPassword);
        EntityException ForbiddenIpDateTime(string senderIp, DateTime? activeFrom, DateTime? activeUntil);

	}
}