using ServiceBus.Exceptions;
using System;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface IAppSettingExceptionFactory
    {
        EntityNotFoundException AppSettingNotFound(Guid appSettingId);
        InvalidDeleteEntityException InvalidAppSettingDelete(Guid appSettingId, Exception ex);
        EntityException DuplicateAppSetting(string key);
        Exception InsertAppSettingError(string key, Guid id, string innerException);
        Exception EncrytError(Exception ex);
        Exception InvalidFile();


    }
}
