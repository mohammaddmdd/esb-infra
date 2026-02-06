using ServiceBus.Dashboard.Core.Business.Exceptions;
using ServiceBus.Exceptions;
using System;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface IModuleApiStepsExceptionFactory
    {
        EntityException DuplicateApiStep(string apiStepName);
        Exception ModuleApiStepNotFound(Guid id);
        Exception InvalidModuleApiStepDelete(string name, Guid moduleApiStepId);
        EntityException RecordNotBelongToModuleApiStep(int wrongId, Guid moduleApiStepId, Type typeOfDetailRecord);
    }
}