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

    public class MediatorExceptionFactory : IMediatorExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public MediatorExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }

        public EntityException DuplicateMediator(string mediatorName)
        {
            return new EntityException("Duplicate Mediator", _stringLocalizer["DuplicateValue", mediatorName], typeof(Core.Business.Entities.Mediator));
        }

        public InvalidDeleteEntityException InvalidMediatorDelete(string mediatorName, Guid mediatorId)
        {
            return new InvalidDeleteEntityException(_stringLocalizer["UnableToDelete", mediatorName], typeof(Core.Business.Entities.Mediator), mediatorId.ToString());

        }

        public EntityNotFoundException MediatorNotFound(Guid mediatorId)
        {
            return new EntityNotFoundException(typeof(Core.Business.Entities.Mediator), mediatorId.ToString());
        }

        public Exception InvalidFile()
        {
            throw new EntityException("Wrong File", _stringLocalizer["FileIsInvalid"], typeof(Core.Business.Entities.Mediator));
        }

        public void ErrorInTransferMediatorFile(Exception ex)
        {
            throw new EntityException(ex.Message, ex.Message, typeof(Core.Business.Entities.Mediator));
        }

        public Exception InsertOrUpdateMediatorError(string nameSpace, Guid id)
        {
            throw new EntityException("Insert Or Update Mediator Error", _stringLocalizer["InsertOrUpdateError", "مدیاتور‌", nameSpace], typeof(Core.Business.Entities.Mediator), id.ToString());
        }
    }
}