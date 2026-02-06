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

    public class RegexRollExceptionFactory : IRegexRollExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public RegexRollExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }
        public EntityException DuplicateRegexRoll(string name)
        {
            return new EntityException("Duplicate RegexRoll", _stringLocalizer["DuplicateValue", name], typeof(RegexRoll));

        }

        public Exception InsertOrUpdateRegexRollError(string name, Guid id)
        {
            throw new EntityException("Insert Or Update RegexRoll Error", _stringLocalizer["InsertOrUpdateError", "عبارت با قاعده‌", name], typeof(RegexRoll), id.ToString());
        }

        public InvalidDeleteEntityException InvalidRegexRollDelete(string name, Guid regexRolld)
        {
            return new InvalidDeleteEntityException(_stringLocalizer["UnableToDelete", name], typeof(RegexRoll), regexRolld.ToString());

        }

        public EntityNotFoundException RegexRollNotFound(Guid regexRollId)
        {
            return new EntityNotFoundException(typeof(RegexRoll), regexRollId.ToString());

        }
    }
}