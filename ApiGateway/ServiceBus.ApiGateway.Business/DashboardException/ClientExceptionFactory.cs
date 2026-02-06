using Microsoft.Extensions.Localization;
using ServiceBus.ApiGateway.Business.Resources;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Exceptions;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public class ClientExceptionFactory : IClientExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public ClientExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }

        public EntityNotFoundException ClientNotFound(int clientId)
        {
            return new EntityNotFoundException(_stringLocalizer["ClientNotFound", clientId.ToString()], typeof(Client), clientId.ToString());
        }

        public EntityException ClientNotBelongToCustomer(int wrongId, int customerId)
        {
            return new EntityException($"Record with id {wrongId} is not belog to Customer with id {customerId}", _stringLocalizer["CustomerRecordDetailIsNotValid", wrongId, customerId], typeof(Client), customerId.ToString());
        }

        public InvalidDeleteEntityException InvalidClientDelete(string clientName, int clientId)
        {
            return new InvalidDeleteEntityException(_stringLocalizer["UnableToDeleteClient", clientName], typeof(Client), clientId.ToString());
        }

        public EntityException DuplicateApiKey(string apiKey)
        {
            return new EntityException($"Duplicate ApiKey ({apiKey})", _stringLocalizer["DuplicateApiKey", apiKey], typeof(Client));
        }

        public EntityNotFoundException ClientIpNotFound(int clientIpId)
        {
            return new EntityNotFoundException(_stringLocalizer["ClientIpNotFound", clientIpId.ToString()], typeof(ClientIp), clientIpId.ToString());
        }

        public EntityException DuplicateIpAddress(string ipAddress)
        {
            return new EntityException($"Duplicate IpAddress ({ipAddress})", _stringLocalizer["DuplicateIpAddress", ipAddress], typeof(ClientIp));
        }

		public EntityException InvalidIpActiveDateTime(string ipAddress)
		{
			return new EntityException($"The ip active datetime value for the ip ({ipAddress}) is invalid", _stringLocalizer["ForbiddenIpDateTime", ipAddress], typeof(ClientIp));
		}

		public EntityException ForbiddenIpDateTime(string senderIp, DateTime? activeFrom, DateTime? activeUntil)
		{
			return new EntityException($"Forbidden operation. the requester ip ({senderIp}) is active only from {activeFrom}, until {activeUntil}", _stringLocalizer["InvalidIpActiveDateTime"], typeof(ClientIp));
		}

		public EntityException InvalidValue(string value)
        {
            return new EntityException($"Invalid Value ({value})", value, typeof(Client));
        }

        public EntityNotFoundException ClientAccountNotFound(int clientAccountId)
        {
            return new EntityNotFoundException(_stringLocalizer["ClientAccountNotFound", clientAccountId.ToString()], typeof(ClientAccount), clientAccountId.ToString());
        }

        public EntityException DuplicateAccountNo(string accountNo)
        {
            return new EntityException($"Duplicate AccountNo ({accountNo})", _stringLocalizer["DuplicateAccountNo", accountNo], typeof(ClientAccount));
        }

        public EntityException DuplicateCIFAuthPassword(string cifAuthPassword)
        {
            return new EntityException($"Duplicate CIFAuthPassword ({cifAuthPassword})", _stringLocalizer["CIFAuthPassword", cifAuthPassword], typeof(Client));
        }
    }
}