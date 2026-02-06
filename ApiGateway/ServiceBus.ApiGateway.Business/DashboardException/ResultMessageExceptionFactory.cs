using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Localization;
using ServiceBus.ApiGateway.Business.Resources;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Exceptions;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public class ResultMessageExceptionFactory: IResultMessageExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public ResultMessageExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }
        public EntityException DuplicateResutMessageRscode(int rscode)
        {
            return new EntityException("Duplicate ResultMessage Rscode", _stringLocalizer["DuplicateValue", rscode], typeof(ResultMessage));
        }

        public EntityException DuplicateResutMessageTitle(string title)
        {
            return new EntityException("Duplicate ResultMessage Title", _stringLocalizer["DuplicateValue", title], typeof(ResultMessage));
        }
        public Exception InvalidResultMessageDelete(int rsCode,string resultMessageFa)
        {
            return new InvalidDeleteEntityException(_stringLocalizer["UnableToDelete", resultMessageFa], typeof(ResultMessage), rsCode.ToString());

        }

        public Exception ResultMessageNotFound(int rsCode)
        {
            return new EntityNotFoundException(typeof(ResultMessage), rsCode.ToString());
        }

        public Exception RedisProviderFailed()
        {
            return new RedisException(_stringLocalizer["UnableToReadOrWrite In Redis"]);
        }

    }
}
