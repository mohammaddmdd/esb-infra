using ServiceBus.Exceptions;
using System;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface IModuleApiAppSettingExceptionFactory
    {
        EntityException DuplicateModuleApiAppSetting(string appSettingId, int moduleApiId);
        Exception InsertModuleApiAppSettingError(Guid appSettingModuleid, int moduleApiId,string innerException);
    }
}
