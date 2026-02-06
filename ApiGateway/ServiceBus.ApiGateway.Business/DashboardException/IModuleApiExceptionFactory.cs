using System;
using ServiceBus.Exceptions;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface IModuleApiExceptionFactory
    {
        EntityNotFoundException ModuleApiNotFound(int moduleApiId);
        EntityNotFoundException ModuleApiPropNotFound(Guid moduleApiPropId);
        EntityNotFoundException ModuleApiStepPropMappingNotFound(Guid propMappingId);
        EntityNotFoundException ModuleApiStepDecisionMappingNotFound(Guid decisionMappingId);
        EntityNotFoundException ModuleApiPropExists(string name);
        EntityNotFoundException ModuleApiNotFound(string operationId);
        EntityException DuplicateItemRoute(string itemRoute);
        EntityException RecordNotBelongToModuleApi(int wrongId, int moduleApiId);
        EntityException RecordNotBelongToModuleApi(int wrongId, int moduleApiId, Type typeOfDetailRecord);
        InvalidDeleteEntityException InvalidModuleApiDelete(string apiName, int moduleApid);
        EntityException DuplicateApiUrl(string apiUrl);
        EntityException DuplicateSoapAction(string soapAction);
        EntityException ModuleApiNotBelongToModule();
        EntityException RequireSoapAction(string apiName);
        Exception InvalidFile();
        Exception MediatorNotFound(string nameSpace);
        Exception InsertOrUpdateModuleApiError(string apiName, string operationId, string innerException);
        Exception InsertOrUpdateSoapModuleApiReplaceItemError(string itemRoute, int id, string innerException);
        Exception InsertOrUpdateModuleApiStepsError(string nameSpace, Guid id, string innerException);
        Exception InsertOrUpdateModuleApiRegexError(string regexInput, Guid id, string innerException);
        EntityException DuplicateInputType(string bankName, string moduleApInputTypeId);
        Exception InputTypeCompileError(string compileError);
        EntityNotFoundException BankNotFound(string bankId);
        Exception InsertOrUpdateModuleApiRegexError(Guid id, string innerException);

    }
}
