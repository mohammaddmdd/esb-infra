using ServiceBus.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface IThrottleExceptionFactory
    {
        EntityNotFoundException ThrottleNotFound(Guid throttleId);
        InvalidDeleteEntityException InvalidThrottleDelete(Guid throttleId, Exception ex);
        EntityException BackupFailed(Exception ex);
        EntityException RestoreFailed(Guid throttleId, Exception ex);

    }
}
