using System;
using Microsoft.Extensions.Localization;
using ServiceBus.ApiGateway.Business.Resources;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Exceptions;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public class ModuleApiExceptionFactory : IModuleApiExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public ModuleApiExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }

        public EntityException DuplicateItemRoute(string itemRoute)
        {
            return new EntityException("Duplicate ItemRoute", _stringLocalizer["DuplicateItemRoute", itemRoute], typeof(SoapModuleApiReplaceItem));
        }

        public EntityException DuplicateApiUrl(string apiUrl)
        {
            return new EntityException("Duplicate ApiUrl", _stringLocalizer["DuplicateValue", apiUrl], typeof(ModuleApi));
        }

        public EntityException DuplicateSoapAction(string soapAction)
        {
            return new EntityException("Duplicate SoapAction", _stringLocalizer["DuplicateValue", soapAction], typeof(ModuleApi));
        }

        public EntityException RequireSoapAction(string apiName)
        {
            return new EntityException($"SoapAction for ApiName:({apiName}) is requied ", _stringLocalizer["SoapActionIsRequired", apiName], typeof(ModuleApi));
        }

        public InvalidDeleteEntityException InvalidModuleApiDelete(string apiName, int moduleApiId)
        {
            return new InvalidDeleteEntityException(_stringLocalizer["UnableToDeleteModuleApi", apiName], typeof(ModuleApi), moduleApiId.ToString());
        }

        public EntityException ModuleApiNotBelongToModule()
        {
            return new EntityException("ModuleApi is not belog to Module", _stringLocalizer["ModuleApiNotBelongToModule"], typeof(ModuleApi));
        }

        public EntityNotFoundException ModuleApiNotFound(string operationId)
        {
            return new EntityNotFoundException(_stringLocalizer["ModuleApiNotFound", operationId.ToString()], typeof(ModuleApi), operationId.ToString());
        }

        public EntityException RecordNotBelongToModuleApi(int wrongId, int moduleApiId)
        {
            return new EntityException("Record is not belog to ModuleApi", _stringLocalizer["ModuleApiRecordDetailIsNotValid", wrongId, moduleApiId], typeof(SoapModuleApiReplaceItem));
        }

        public EntityException RecordNotBelongToModuleApi(int wrongId, int moduleApiId, Type typeOfDetailRecord)
        {
            return new EntityException("Record is not belog to ModuleApi", _stringLocalizer["ModuleApiRecordDetailIsNotValid", wrongId, moduleApiId], typeOfDetailRecord);
        }

        public Exception InvalidFile()
        {
            throw new EntityException("Wrong File", _stringLocalizer["FileIsInvalid"], typeof(ModuleApi));
        }

        public Exception InsertOrUpdateModuleApiError(string apiName, string id, string innerException)
        {
            throw new EntityException("Insert Or Update ModuleApi Error", _stringLocalizer["InsertOrUpdateError", "سرویس‌", apiName], typeof(ModuleApi), id.ToString(), innerException);

        }

        public Exception InsertOrUpdateSoapModuleApiReplaceItemError(string itemRoute, int id, string innerException)
        {
            throw new EntityException("Insert Or Update SoapModuleApiReplaceItem Error", _stringLocalizer["InsertOrUpdateError", "Soap Module Api Replace Item‌", itemRoute], typeof(SoapModuleApiReplaceItem), id.ToString(), innerException);
        }

        public Exception InsertOrUpdateModuleApiStepsError(string nameSpace, Guid id, string innerException)
        {
            throw new EntityException("Insert Or Update ModuleApiSteps Error", _stringLocalizer["InsertOrUpdateError", "Module Api Step", nameSpace], typeof(ModuleApiStep), id.ToString(), innerException);
        }

        public Exception InsertOrUpdateModuleApiRegexError(string regexInput, Guid id, string innerException)
        {
            throw new EntityException("Insert Or Update ModuleApiRegex Error", _stringLocalizer["InsertOrUpdateError", "عبارت با قاعده‌ی سرویس", regexInput], typeof(ModuleApiRegex), id.ToString(), innerException);
        }

        public EntityNotFoundException ModuleApiNotFound(int moduleApiId)
        {
            return new EntityNotFoundException(_stringLocalizer["ModuleApiNotFound", moduleApiId.ToString()], typeof(ModuleApi), moduleApiId.ToString());

        }

        public EntityNotFoundException BankNotFound(string bankId)
        {
            return new EntityNotFoundException(_stringLocalizer["BankNotFound"], typeof(Bank), bankId.ToString());

        }

        public EntityException DuplicateInputType(string bankName, string moduleApiInputTypeId)
        {
            return new EntityException("Duplicate InputType", _stringLocalizer["DuplicateValue", bankName], typeof(ModuleApiInputOutputType), moduleApiInputTypeId);
        }


        public Exception InputTypeCompileError(string compileError)
        {
            throw new EntityException("Compile Error", compileError, typeof(ModuleApiInputOutputType), compileError);
        }


        public Exception InsertOrUpdateModuleApiRegexError(Guid id, string innerException)
        {
            throw new EntityException("Insert Or Update ModuleApiInputType Error", _stringLocalizer["InsertOrUpdateError"], typeof(ModuleApiInputOutputType), id.ToString(), innerException);
        }

        public EntityNotFoundException ModuleApiPropNotFound(Guid moduleApiPropId)
        {
            return new EntityNotFoundException(_stringLocalizer["ModuleApiPropNotFound", moduleApiPropId.ToString()], typeof(ModuleApiProp), moduleApiPropId.ToString());
        }

        public EntityNotFoundException ModuleApiStepPropMappingNotFound(Guid propMappingId)
        {
            return new EntityNotFoundException(_stringLocalizer["ModuleApiStepPropMappingNotFound", propMappingId.ToString()], typeof(ModuleApiStepPropMapping), propMappingId.ToString());
        }

        public EntityNotFoundException ModuleApiPropExists(string name)
        {
            return new EntityNotFoundException(_stringLocalizer["ModuleApiPropExists", name], typeof(ModuleApiProp), name);
        }

        public Exception MediatorNotFound(string nameSpace)
        {
            throw new EntityException("Mediator namespace not found", $"مدیاتور جهت انجام عملیات یافت نشد ({nameSpace})", typeof(Core.Business.Entities.Mediator));
        }

        public EntityNotFoundException ModuleApiStepDecisionMappingNotFound(Guid decisionMappingId)
        {
            return new EntityNotFoundException(_stringLocalizer["ModuleApiStepPropMappingNotFound", decisionMappingId.ToString()], typeof(ModuleApiStepDecision), decisionMappingId.ToString());
        }
    }
}
