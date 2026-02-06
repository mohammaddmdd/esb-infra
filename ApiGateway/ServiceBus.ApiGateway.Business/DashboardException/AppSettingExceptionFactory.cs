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

    public class AppSettingExceptionFactory : IAppSettingExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public AppSettingExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }

        public EntityException DuplicateAppSetting(string name)
        {
            return new EntityException("Duplicate appsetting", _stringLocalizer["DuplicateValue", name], typeof(AppSetting));

        }

        public InvalidDeleteEntityException InvalidAppSettingDelete(Guid appSettingId, Exception ex)
        {
            return new InvalidDeleteEntityException(_stringLocalizer["UnableToDelete", ex.Message], typeof(AppSetting), appSettingId.ToString());

        }

        public EntityNotFoundException AppSettingNotFound(Guid appSettingId)
        {
            return new EntityNotFoundException(typeof(AppSetting), appSettingId.ToString());
        }

        public Exception InsertAppSettingError(string key,Guid id,string innerException)
        {
            throw new EntityException("Insert Or Update AppSetting Error", _stringLocalizer["InsertOrUpdateError","تنظیمات " ,key], typeof(AppSetting),id.ToString(), innerException);
        }

        public Exception EncrytError(Exception ex)
        {
            throw new Exception("Error In Encrytion.", ex);
        }
        public Exception InvalidFile()
        {
            throw new EntityException("Wrong File", _stringLocalizer["FileIsInvalid"], typeof(AppSetting));
        }


    }
}