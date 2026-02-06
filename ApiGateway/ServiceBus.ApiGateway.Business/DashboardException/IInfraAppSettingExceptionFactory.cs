using ServiceBus.Exceptions;
using System;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface IInfraAppSettingExceptionFactory
    {
        EntityNotFoundException InfraAppSettingNotFound(Guid InfraAppSettingId);
        EntityNotFoundException InfraAppSettingNotFound(string key, string appName);
        InvalidDeleteEntityException InvalidInfraAppSettingDelete(Guid InfraAppSettingId, Exception ex);
        EntityException DuplicateInfraAppSetting(string key, string appName);
        Exception InsertInfraAppSettingError(string key, Guid id, string innerException);
        Exception InsertInfraAppSettingError(string key, string appName);
        Exception EncrytError(Exception ex);
        Exception InvalidFile();

		EntityNotFoundException InfraAppSettingValueNotFound(Guid InfraAppSettingValueId);
		InvalidDeleteEntityException InvalidInfraAppSettingValueDelete(Guid InfraAppSettingValueId, Exception ex);
		EntityException DuplicateInfraAppSettingValue(string id, string bankName);
		Exception InsertInfraAppSettingValueError(string key, Guid id, string innerException);
	}
}
