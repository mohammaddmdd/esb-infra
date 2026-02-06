using Microsoft.Extensions.Localization;
using ServiceBus.ApiGateway.Business.Resources;
using ServiceBus.Exceptions;
using System;
using ThrottleEntity = ServiceBus.ApiGateway.Core.Business.Entities.Throttle;


namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public class ThrottleExceptionFactory : IThrottleExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public ThrottleExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }

        public EntityException BackupFailed(Exception ex)
        {
            return new EntityException("Backup Failed.", _stringLocalizer["BackupFailed", ex.Message], typeof(ThrottleEntity));
        }

        public InvalidDeleteEntityException InvalidThrottleDelete(Guid throttleId, Exception ex)
        {
            return new InvalidDeleteEntityException(_stringLocalizer["UnableToDelete", ex.Message], typeof(ThrottleEntity), throttleId.ToString());
        }

        public EntityException RestoreFailed(Guid throttleId, Exception ex)
        {
            return new EntityException("Restore Failed.", _stringLocalizer["RestoreFailed", ex.Message], typeof(ThrottleEntity), throttleId.ToString());
        }

        public EntityNotFoundException ThrottleNotFound(Guid throttleId)
        {
            return new EntityNotFoundException(typeof(ThrottleEntity), throttleId.ToString());
        }
    }
}
