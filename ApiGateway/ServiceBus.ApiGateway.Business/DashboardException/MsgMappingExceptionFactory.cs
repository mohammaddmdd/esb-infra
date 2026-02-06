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
    public class MsgMappingExceptionFactory : IMsgMappingExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public MsgMappingExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }

        public EntityException DuplicateMsgMapping(string sourceName, string sourceRsCode)
        {
            return new EntityException("Duplicate Third Party MsgMappings", _stringLocalizer["DuplicateValue", sourceName, sourceRsCode], typeof(ThirdPartyMsgMapping));
        }

        public Exception InvalidMsgMappingDelete(string sourceName, string sourceRsCode)
        {
            return new InvalidDeleteEntityException(_stringLocalizer["UnableToDelete"], typeof(ResultMessage), sourceName + ":" + sourceRsCode);
        }

        public Exception MsgMappingNotFound(string sourceName, string sourceRsCode)
        {
            return new EntityNotFoundException(typeof(ThirdPartyMsgMapping), sourceName+":"+ sourceRsCode);
        }

        public Exception RedisProviderFailed()
        {
            throw new NotImplementedException();
        }
        public Exception ResultMessageNotFound(int rsCode)
        {
            return new EntityNotFoundException(typeof(ResultMessage), rsCode.ToString());
        }
        public EntityException ReservedMsgMapping(string sourceName, string sourceRsCode)
        {
            return new EntityException("Reserved RsCode Third Party MsgMappings", _stringLocalizer["Can not use ReservedRsCode", sourceName, sourceRsCode], typeof(ThirdPartyMsgMapping));
        }
    }
}
