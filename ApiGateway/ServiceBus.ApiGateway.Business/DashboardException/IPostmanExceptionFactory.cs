using ServiceBus.Exceptions;
using System;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface IPostmanExceptionFactory
    {
        EntityException ModulePostmanNotFound(int moduleId);

        EntityException InvalidModuleId(int moduleId);

        EntityException DownloadPostmanThrowException(Exception ex);

        EntityException ModuleApiPostmanNotFound(int moduleApiId);

        EntityException InvalidModuleApiId(int moduleApiId);

        EntityException InsertModuleApiPostmanThrowException(Exception ex, int moduleApiId);

        EntityException InsertModuleApiPostmanItemThrowException(Exception ex);

        EntityException InvalidJsonFormatThrowException(Exception ex);

        EntityException DeleteModulePostmanItemThrowException(Exception ex, long moduleApiPostmanItemId);

        EntityException ModuleApiPostmanItemNotFound(long moduleApiPostmanItemId);

        EntityException UpdateModuleApiPostmanItemThrowException(Exception ex, long moduleApiPostmanItemId);

        EntityException InvalidJsonItem();
    }
}