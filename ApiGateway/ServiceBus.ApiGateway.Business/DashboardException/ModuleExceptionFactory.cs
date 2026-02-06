using System;
using Microsoft.Extensions.Localization;
using ServiceBus.ApiGateway.Business.Resources;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Core.Business.Exceptions;
using ServiceBus.Exceptions;

namespace ServiceBus.ApiGateway.Business.DashboardException
{

    public class ModuleExceptionFactory : IModuleExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public ModuleExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }

        public EntityException DuplicateItemRoute(string itemRoute)
        {
            return new EntityException("Duplicate ItemRoute", _stringLocalizer["DuplicateItemRoute", itemRoute], typeof(SoapModuleApiReplaceItem));
        }

        public EntityException DuplicateModuleSection()
        {
            return new EntityException("Duplicate ModuleSection", _stringLocalizer["DuplicateValue", _stringLocalizer["ModuleSection"]], typeof(Module));
        }

        public EntityException DuplicateHeader()
        {
            return new EntityException("Duplicate Header", _stringLocalizer["DuplicateValue", _stringLocalizer["Header"]], typeof(Module));
        }

        public EntityNotFoundException HeaderNotFound(int headerId)
        {
            return new EntityNotFoundException(_stringLocalizer["HeaderNotFound", headerId.ToString()], typeof(Header), headerId.ToString());
        }

        public InvalidDeleteEntityException InvalidModuleDelete(string moduleName, int moduleId)
        {
            return new InvalidDeleteEntityException(_stringLocalizer["UnableToDeleteModule", moduleName], typeof(Module), moduleId.ToString());
        }

        public EntityNotFoundException ModuleNotFound(int moduleId)
        {
            return new EntityNotFoundException(typeof(Module), moduleId.ToString());
        }

        public EntityException RecordNotBelongToModule(int wrongId, int moduleId, Type typeOfDetailRecord)
        {
            return new EntityException("Record is not belog to Module", _stringLocalizer["ModuleRecordDetailIsNotValid", wrongId, moduleId], typeOfDetailRecord);
        }

        public EntityException SoapTargetNamespaceIsRequired()
        {
            return new EntityException("SoapTargetNamespace is required", _stringLocalizer["ValueIsRequied", _stringLocalizer["SoapTargetNamespace"]], typeof(Module));
        }
        public EntityException WsdlContentIsNotValid()
        {
            return new EntityException("Wsdl content is not valid", _stringLocalizer["WsdlContentIsNotValid"], typeof(Module));
        }
        public ServerException WsdlIsNotSaved(int moduleId)
        {
            return new ServerException($"Wsdl for module ({moduleId}) is not saved",
                _stringLocalizer["WsdlIsNotSaved"]);
        }
        public ServerException WsdlFileNotFound(string path)
        {
            return new ServerException($"No file found on path ({path})", _stringLocalizer["WsdlFileNotFound"]);
        }
    }
}