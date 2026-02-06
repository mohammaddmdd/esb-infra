using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.Helpers
{
    public static class SemaphorSlimHelper
    {
        public static SemaphoreSlim Trigger { get; set; }
    }

    public static class SemaphorSlimExtensions
    {
        public static async Task LockAsync(this SemaphoreSlim semaphore, TimeSpan? timeout)
        {
            if (semaphore == null)
                throw new ArgumentNullException(nameof(semaphore));
            await semaphore.WaitAsync(timeout.GetValueOrDefault());
        }

        public static async Task LockAsync(this SemaphoreSlim semaphore)
        {
            if (semaphore == null)
                throw new ArgumentNullException(nameof(semaphore));
            await semaphore.WaitAsync();
        }

        public static void SafeRelease(this SemaphoreSlim semaphore)
        {
            if (semaphore == null)
                throw new ArgumentNullException(nameof(semaphore));
            try
            {
                semaphore.Release();
            }
            catch
            {                
            }
        }
    }
}
