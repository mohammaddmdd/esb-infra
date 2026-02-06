using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.Exceptions;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface IResultMessageExceptionFactory
    {
        EntityException DuplicateResutMessageRscode(int rscode);
        EntityException DuplicateResutMessageTitle(string title);
        Exception InvalidResultMessageDelete(int rsCode, string resultMessageFa);
        Exception ResultMessageNotFound(int rsCode);
        Exception RedisProviderFailed();
    }
}
