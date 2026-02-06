using Microsoft.Extensions.Localization;
using ServiceBus.ApiGateway.Business.Resources;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Core.Business.Exceptions;
using ServiceBus.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.DashboardException
{

    public class InfraAppSettingExceptionFactory : IInfraAppSettingExceptionFactory
	{
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public InfraAppSettingExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }

        public EntityException DuplicateInfraAppSetting(string key, string appName)
        {
            return new EntityException($"Duplicate InfraAppSetting - Path:{key} - AppName:{appName}", _stringLocalizer["DuplicateValue", key], typeof(InfraAppSetting));
        }

        public InvalidDeleteEntityException InvalidInfraAppSettingDelete(Guid infraAppSettingId, Exception ex)
        {
            return new InvalidDeleteEntityException(_stringLocalizer["UnableToDelete", ex.Message], typeof(InfraAppSetting), infraAppSettingId.ToString());

        }

        public EntityNotFoundException InfraAppSettingNotFound(Guid infraAppSettingId)
        {
            return new EntityNotFoundException($"NotFound InfraAppSetting", typeof(InfraAppSetting), infraAppSettingId.ToString());
        }

        public EntityNotFoundException InfraAppSettingNotFound(string key, string appName)
        {
            return new EntityNotFoundException($"NotFound InfraAppSetting - Path:{key} - AppName:{appName}", typeof(InfraAppSetting), key);
        }

        public Exception InsertInfraAppSettingError(string key,Guid id,string innerException)
        {
            throw new EntityException("Insert Or Update InfraAppSetting Error", _stringLocalizer["InsertOrUpdateError","تنظیمات " ,key], typeof(InfraAppSetting),id.ToString(), innerException);
        }

        public Exception InsertInfraAppSettingError(string key, string appName)
        {
            throw new EntityException("Insert Or Update InfraAppSetting Error", _stringLocalizer["InsertOrUpdateError", "تنظیمات ", key], typeof(InfraAppSetting), appName);
        }

        public Exception EncrytError(Exception ex)
        {
            throw new Exception("Error In Encrytion.", ex);
        }
        public Exception InvalidFile()
        {
            throw new EntityException("Wrong File", _stringLocalizer["FileIsInvalid"], typeof(InfraAppSetting));
        }

		public EntityNotFoundException InfraAppSettingValueNotFound(Guid InfraAppSettingValueId)
		{
			return new EntityNotFoundException($"NotFound InfraAppSettingValue", typeof(InfraAppSettingValue), InfraAppSettingValueId.ToString());
		}

		public InvalidDeleteEntityException InvalidInfraAppSettingValueDelete(Guid InfraAppSettingValueId, Exception ex)
		{
			return new InvalidDeleteEntityException(_stringLocalizer["UnableToDelete", ex.Message], typeof(InfraAppSettingValue), InfraAppSettingValueId.ToString());
		}

		public EntityException DuplicateInfraAppSettingValue(string id, string bankName)
		{
			return new EntityException($"Duplicate InfraAppSettingValue - BankName:{bankName}", _stringLocalizer["DuplicateValue", bankName], typeof(InfraAppSettingValue));
		}

		public Exception InsertInfraAppSettingValueError(string key, Guid id, string innerException)
		{
			throw new EntityException("Insert Or Update InfraAppSettingValue Error", _stringLocalizer["InsertOrUpdateError", "تنظیمات ", key], typeof(InfraAppSettingValue), id.ToString(), innerException);
		}
    }
}