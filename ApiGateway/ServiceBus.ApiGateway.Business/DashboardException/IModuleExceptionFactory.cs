using ServiceBus.Dashboard.Core.Business.Exceptions;
using ServiceBus.Exceptions;
using System;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface IModuleExceptionFactory
    {
        EntityNotFoundException ModuleNotFound(int moduleId);
        EntityException DuplicateModuleSection();
        InvalidDeleteEntityException InvalidModuleDelete(string moduleName, int moduleId);
        EntityNotFoundException HeaderNotFound(int headerId);
        EntityException RecordNotBelongToModule(int wrongId, int moduleId, Type typeOfDetailRecord);
        EntityException SoapTargetNamespaceIsRequired();
        EntityException WsdlContentIsNotValid();
        ServerException WsdlIsNotSaved(int moduleId);
        ServerException WsdlFileNotFound(string path);
        EntityException DuplicateHeader();
    }
}