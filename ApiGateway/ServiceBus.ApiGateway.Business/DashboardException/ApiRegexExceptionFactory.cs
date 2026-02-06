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

    public class ApiRegexExceptionFactory : IModuleApiRegexExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public ApiRegexExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }
        public EntityException DuplicateRegexForInput(string inputRegex)
        {
            return new EntityException("Duplicate Api Regex", _stringLocalizer["DuplicateValue", inputRegex], typeof(ModuleApiRegex));
        }

        public Exception InvalidApiRegexDelete(Guid id , string name)
        {
            return new InvalidDeleteEntityException(_stringLocalizer["UnableToDelete", name], typeof(ModuleApiRegex), id.ToString());
        }

        public Exception ApiRegexNotFound(Guid id)
        {
            return new EntityNotFoundException(typeof(ModuleApiRegex), id.ToString());
        }
    }
}