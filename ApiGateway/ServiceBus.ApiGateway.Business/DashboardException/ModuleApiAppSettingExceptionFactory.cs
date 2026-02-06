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

    public class ModuleApiAppSettingExceptionFactory : IModuleApiAppSettingExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public ModuleApiAppSettingExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }

        public EntityException DuplicateModuleApiAppSetting(string appSettingId, int moduleApiId)
        {
            return new EntityException("Duplicate moduleApiAppSetting", _stringLocalizer["DuplicateValue", appSettingId + "_" + moduleApiId], typeof(ModuleApiAppSetting));

        }

        public Exception InsertModuleApiAppSettingError(Guid appSettingId, int moduleApiId, string innerException)
        {
            throw new EntityException("Insert Or Update ModuleApiAppSetting Error", _stringLocalizer["InsertOrUpdateError", "تنظیمات ", appSettingId.ToString()], typeof(ModuleApiAppSetting), moduleApiId.ToString(), innerException);
        }

    }
}