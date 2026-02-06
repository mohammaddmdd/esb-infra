using Apache.NMS;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ServiceBus.QueueProvider.Models
{
    public class AsyncMessageHelper : IAsyncMessageHelper
    {
        public IMessage Message { get; set; }
        public SemaphoreSlim Trigger { get; set; }
        public AsyncMessageHelper()
        {
            Trigger = new SemaphoreSlim(0);              
        }        
        public void Dispose()
        {
            try
            {
                Trigger.Dispose();
                Message = null;
            }
            catch { }           
        }          
    }
    public static class SemaphorSlimExtensions
    {     
        public static async Task<IDisposable> LockAsync(this SemaphoreSlim semaphore ,TimeSpan? timeout)
        {
            if (semaphore == null)
                throw new ArgumentNullException(nameof(semaphore));
            AutoReleaseSemaphoreWrapper wrapper;
            using (wrapper = new AutoReleaseSemaphoreWrapper(semaphore)) 
                await semaphore.WaitAsync(timeout.GetValueOrDefault());
            return wrapper;
        }
    }
    public class AutoReleaseSemaphoreWrapper : IDisposable
    {
        private readonly SemaphoreSlim _semaphore;
        public AutoReleaseSemaphoreWrapper(SemaphoreSlim semaphore)
        {
            _semaphore = semaphore;
        }
        public void Dispose()
        {
            try
            {
                _semaphore.Release();
            }
            catch { }
        }
    }
}
