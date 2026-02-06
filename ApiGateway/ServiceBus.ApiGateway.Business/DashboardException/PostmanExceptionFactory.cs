using Microsoft.Extensions.Localization;
using ServiceBus.ApiGateway.Business.Resources;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Exceptions;
using System;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public class PostmanExceptionFactory : IPostmanExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;
        public PostmanExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }

        public EntityNotFoundException PostmanNotFound(long ModuleApiPostmanId)
        {
            return new EntityNotFoundException(typeof(ModuleApiPostman), ModuleApiPostmanId.ToString());
        }

        public InvalidDeleteEntityException InvalidModuleApiPostmanDelete(long id, string moduleTitle)
        {
            return new InvalidDeleteEntityException(_stringLocalizer["UnableToDelete"], typeof(ModuleApiPostman), id.ToString());
        }

        public EntityException ModulePostmanNotFound(int moduleId)
        {
            return new EntityException("postman برای ماژول یافت نشد", $"Postman for Module {moduleId} not found", typeof(ModuleApiPostman), moduleId.ToString());
        }

        public EntityException InvalidModuleId(int moduleId)
        {
            return new EntityException("ماژول نامعتبر می باشد", $"invalid ModuleId {moduleId}", typeof(ModuleApiPostman), moduleId.ToString());
        }

        public EntityException DownloadPostmanThrowException(Exception ex)
        {
            return new EntityException(ex.Message, ex.Message, typeof(ModuleApiPostman));
        }

        public EntityException ModuleApiPostmanNotFound(int moduleApiId)
        {
            return new EntityException("برای سرویس postman یافت نشد", $"Postman for ModuleApi {moduleApiId} not found", typeof(ModuleApiPostman), moduleApiId.ToString());
        }

        public EntityException InvalidModuleApiId(int moduleApiId)
        {
            return new EntityException("سرویس نامعتبر می باشد", $"invalid ModuleApiId {moduleApiId}", typeof(ModuleApiPostman), moduleApiId.ToString());
        }

        public EntityException InsertModuleApiPostmanThrowException(Exception ex, int moduleApiId)
        {
            return new EntityException($"InsertModuleApiPostmanThrowException: {ex.Message}", $"ثبت postman با خطا مواجه شد: {ex.Message}", typeof(ModuleApiPostman), moduleApiId.ToString());
        }

        public EntityException DeleteModulePostmanItemThrowException(Exception ex, long moduleApiPostmanItemId)
        {
            return new EntityException($"DeleteModulePostmanItemThrowException: {ex.Message}", $"حذف postman item با خطا مواجه شد: {ex.Message}", typeof(ModuleApiPostmanItem), moduleApiPostmanItemId.ToString());
        }

        public EntityException ModuleApiPostmanItemNotFound(long moduleApiPostmanItemId)
        {
            return new EntityException("item postman یافت نشد", $"ModuleApiPostmanItemNotFound: {moduleApiPostmanItemId}", typeof(ModuleApiPostmanItem), moduleApiPostmanItemId.ToString());
        }

        public EntityException UpdateModuleApiPostmanItemThrowException(Exception ex, long moduleApiPostmanItemId)
        {
            return new EntityException($"UpdateModuleApiPostmanItemThrowException: {ex.Message}", $"ویرایش postman item با خطا مواجه شد: {ex.Message}", typeof(ModuleApiPostmanItem), moduleApiPostmanItemId.ToString());
        }

        public EntityException InsertModuleApiPostmanItemThrowException(Exception ex)
        {
            return new EntityException($"InsertModuleApiPostmanItemThrowException: {ex.Message}", $"ثبت postman item با خطا مواجه شد: {ex.Message}", typeof(ModuleApiPostmanItem));
        }

        public EntityException InvalidJsonFormatThrowException(Exception ex)
        {
            return new EntityException($"InvalidJsonFormatThrowException: {ex.Message}", $"فرمت json وارد شده نامعتبر می باشد: {ex.Message}", typeof(ModuleApiPostmanItem));
        }

        public EntityException InvalidJsonItem()
        {
            return new EntityException("مقدار json وارد شده نامعتبر می باشد", $"Invalid json item", typeof(ModuleApiPostmanItem));
        }
    }
}