using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.Exceptions;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface IMsgMappingExceptionFactory
    {
        EntityException DuplicateMsgMapping(string sourceName, string sourceRsCode);
        Exception InvalidMsgMappingDelete(string sourceName, string sourceRsCode);
        Exception MsgMappingNotFound(string sourceName, string sourceRsCode);
        Exception RedisProviderFailed();
        Exception ResultMessageNotFound(int rsCode);
        EntityException ReservedMsgMapping(string sourceName, string sourceRsCode);
    }
}
