using Spring.Threading;
using Spring.Util;
using System;

namespace ServiceBus.QueueProvider.Models
{
    public sealed class LogicalThreadContext
    {
        private static IThreadStorage threadStorage = new ThreadStaticStorage();// new CallContextStorage();
        public static void SetStorage(IThreadStorage storage)
        {
            AssertUtils.ArgumentNotNull(storage, "storage");
            threadStorage = storage;
        }

        private LogicalThreadContext()
        {
            throw new NotSupportedException("must not be instantiated");
        }

        public static object GetData(string name)
        {
            return threadStorage.GetData(name);
        }

        public static void SetData(string name, object value)
        {
            threadStorage.SetData(name, value);
        }

        public static void FreeNamedDataSlot(string name)
        {
            threadStorage.FreeNamedDataSlot(name);
        }
    }
}
