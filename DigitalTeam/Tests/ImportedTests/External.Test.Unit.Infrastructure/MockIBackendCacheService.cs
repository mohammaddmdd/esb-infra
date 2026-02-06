using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace External.Test.Unit.Infrastructure
{
    public interface MockIBackendCacheService
    {
        Task<T> GetKey<T>(string key) where T : class;
    }
}
