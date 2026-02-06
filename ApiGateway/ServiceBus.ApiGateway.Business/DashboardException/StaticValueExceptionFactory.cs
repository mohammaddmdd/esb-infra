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

    public class StaticValueExceptionFactory : IStaticValueExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public StaticValueExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }

        public EntityException DuplicateStaticValue(string name)
        {
            return new EntityException("Duplicate appsetting", _stringLocalizer["DuplicateValue", name], typeof(StaticValue));

        }

        public InvalidDeleteEntityException InvalidStaticValueDelete(Guid appSettingId, Exception ex)
        {
            return new InvalidDeleteEntityException(_stringLocalizer["UnableToDelete", ex.Message], typeof(StaticValue), appSettingId.ToString());

        }

        public EntityNotFoundException StaticValueNotFound(Guid appSettingId)
        {
            return new EntityNotFoundException(typeof(StaticValue), appSettingId.ToString());
        }

        public EntityNotFoundException StaticValueNotFound(string tableName, int id)
        {
            return new EntityNotFoundException(typeof(StaticValue), tableName + "_"+ id.ToString());
        }


        public Exception InsertStaticValueError(string name,Guid id,string innerException)
        {
            throw new EntityException("Insert Or Update StaticValue Error", _stringLocalizer["InsertOrUpdateError","مقادیر ثابت " ,name], typeof(StaticValue),id.ToString(), innerException);
        }

        public EntityException InvalidStaticValue(string name)
        {
            return new EntityNotFoundException(typeof(StaticValue), name);
        }
    }
}