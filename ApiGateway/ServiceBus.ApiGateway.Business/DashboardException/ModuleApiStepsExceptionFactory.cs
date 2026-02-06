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

    public class ModuleApiStepsExceptionFactory : IModuleApiStepsExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public ModuleApiStepsExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }
        public EntityException DuplicateApiStep(string apiStepName)
        {
            return new EntityException("Duplicate ApiStep", _stringLocalizer["DuplicateValue", apiStepName], typeof(ModuleApiStep));

        }


        public Exception InvalidModuleApiStepDelete(string name, Guid moduleApiStepId)
        {
            return new InvalidDeleteEntityException(_stringLocalizer["UnableToDelete", name], typeof(ModuleApiStep), moduleApiStepId.ToString());

        }

        public Exception ModuleApiStepNotFound(Guid id)
        {
            return new EntityNotFoundException(typeof(ModuleApiStep), id.ToString());

        }


        public EntityException RecordNotBelongToModuleApiStep(int wrongId, Guid moduleApiStepId, Type typeOfDetailRecord)
        {
            return new EntityException("Record is not belog to ModuleApiStep", _stringLocalizer["ModuleApiStepRecordDetailIsNotValid", wrongId, moduleApiStepId], typeOfDetailRecord);
        }

    }
}