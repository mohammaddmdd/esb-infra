using Microsoft.Extensions.Localization;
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

    public class MediatorRegexExceptionFactory : IMediatorRegexExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public MediatorRegexExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }
        public EntityException DuplicateRegexForInput(string inputRegex)
        {
            return new EntityException("Duplicate Mediator Regex", _stringLocalizer["DuplicateValue", inputRegex], typeof(MediatorRegex));
        }

        public Exception InsertOrUpdateMediatorRegexError(string regexInput, Guid id)
        {
            throw new EntityException("Insert Or Update MediatorRegex Error", _stringLocalizer["InsertOrUpdateError", "عبارت با قاعده‌ی مدیاتور", regexInput], typeof(MediatorRegex), id.ToString());
        }

        public Exception InvalidMediatorRegexDelete(Guid id , string name)
        {
            return new InvalidDeleteEntityException(_stringLocalizer["UnableToDelete", name], typeof(MediatorRegex), id.ToString());
        }

        public Exception MediatorRegexNotFound(Guid id)
        {
            return new EntityNotFoundException(typeof(MediatorRegex), id.ToString());
        }
    }
}