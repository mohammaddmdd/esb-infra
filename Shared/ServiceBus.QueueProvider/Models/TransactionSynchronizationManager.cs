using ServiceBus.QueueProvider.Interfaces;
using Spring.Core;
using Spring.Util;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ServiceBus.QueueProvider.Models
{
    public sealed class TransactionSynchronizationManager
    {
        #region Logging

        private static readonly Common.Logging.ILog LOG = Common.Logging.LogManager.GetLogger(typeof(TransactionSynchronizationManager));

        #endregion

        #region Fields 
        
        private static readonly string syncsDataSlotName = "Transactions:syncList";

        private static readonly string resourcesDataSlotName = "Transactions:resources";

        private static readonly string currentTxReadOnlyDataSlotName = "Transactions:currentTxReadOnly";

        private static readonly string currentTxNameDataSlotName = "Transactions:currentTxName";

        private static readonly string currentTxIsolationLevelDataSlotName = "Transactions:currentTxIsolationLevel";

        private static readonly string actualTxActiveDataSlotName = "Transactions:actualTxActive";

        private static IComparer syncComparer = new OrderComparator();

        #endregion

        #region Management of transaction-associated resource handles       
        public static IDictionary ResourceDictionary
        {
            get
            {
                IDictionary resources = LogicalThreadContext.GetData(resourcesDataSlotName) as IDictionary;
                if (resources != null)
                {
                    //TODO add readonly wrapper in Spring.Collections.
                    return resources;
                }
                else
                {
                    return new Hashtable();
                }
            }
        }

        public static bool HasResource(Object key)
        {
            AssertUtils.ArgumentNotNull(key, "Key must not be null");
            return ResourceDictionary.Contains(key);
        }

        public static object GetResource(Object key)
        {
            AssertUtils.ArgumentNotNull(key, "Key must not be null");
            IDictionary resources = LogicalThreadContext.GetData(resourcesDataSlotName) as IDictionary;
            if (resources == null)
            {
                return null;
            }
            if (!resources.Contains(key))
            {
                return null;
            }
            object val = resources[key];

            if (val != null && LOG.IsDebugEnabled)
            {
                LOG.Debug("Retrieved value [" + Describe(val) + "] for key [" + Describe(key) + "] bound to thread [" +
                    SystemUtils.ThreadId + "]");
            }
            return val;
        }

        public static void BindResource(Object key, Object value)
        {
            AssertUtils.ArgumentNotNull(key, "Key value for thread local storage of transactional resources must not be null");
            AssertUtils.ArgumentNotNull(value, "Transactional resource to bind to thread local storage must not be null");
            IDictionary resources = (IDictionary)LogicalThreadContext.GetData(resourcesDataSlotName);
            if (resources == null)
            {
                resources = new Hashtable();
                LogicalThreadContext.SetData(resourcesDataSlotName, resources);
            }
            if (resources.Contains(key))
            {
                throw new InvalidOperationException("Already value [" + resources[key] + "] for key [" + key +
                        "] bound to thread [" + SystemUtils.ThreadId + "]");
            }
            resources.Add(key, value);
            if (LOG.IsDebugEnabled)
            {
                LOG.Debug("Bound value [" + Describe(value) + "] for key [" + Describe(key) + "] to thread [" +
                    SystemUtils.ThreadId + "]");
            }
        }

        public static object UnbindResource(Object key)
        {
            AssertUtils.ArgumentNotNull(key, "Key must not be null");

            IDictionary resources = LogicalThreadContext.GetData(resourcesDataSlotName) as IDictionary;
            if (resources == null || !resources.Contains(key))
            {
                throw new InvalidOperationException("No value for key [" + key + "] bound to thread [" +
                    SystemUtils.ThreadId + "]");
            }
            Object val = resources[key];
            resources.Remove(key);
            if (resources.Count == 0)
            {
                LogicalThreadContext.FreeNamedDataSlot(resourcesDataSlotName);
            }
            if (LOG.IsDebugEnabled)
            {
                LOG.Debug("Removed value [" + Describe(val) + "] for key [" + Describe(key) + "] from thread [" +
                    SystemUtils.ThreadId + "]");
            }
            return val;
        }

        #endregion

        public static void InitSynchronization()
        {
            if (SynchronizationActive)
            {
                throw new InvalidOperationException("Cannot activate transaction synchronization - already active");
            }
            if (LOG.IsDebugEnabled)
            {
                LOG.Debug("Initializing transaction synchronization");
            }
            ArrayList syncs = new ArrayList();
            LogicalThreadContext.SetData(syncsDataSlotName, syncs);
        }

        public static void ClearSynchronization()
        {
            if (!SynchronizationActive)
            {
                throw new InvalidOperationException("Cannot deactivate transaction synchronization - not active");
            }
            if (LOG.IsDebugEnabled)
            {
                LOG.Debug("Clearing transaction synchronization");
            }
            LogicalThreadContext.FreeNamedDataSlot(syncsDataSlotName);
        }

        public static void Clear()
        {
            ClearSynchronization();
            CurrentTransactionName = null;
            CurrentTransactionReadOnly = false;
            CurrentTransactionIsolationLevel = IsolationLevel.Unspecified;
            ActualTransactionActive = false;
        }

        public static void RegisterSynchronization(ITransactionSynchronization synchronization)
        {
            AssertUtils.ArgumentNotNull(synchronization, "TransactionSynchronization must not be null");
            if (!SynchronizationActive)
            {
                throw new InvalidOperationException("Transaction synchronization is not active");
            }
            ArrayList syncs = LogicalThreadContext.GetData(syncsDataSlotName) as ArrayList;
            if (syncs != null)
            {
                object root = syncs.SyncRoot;
                lock (root)
                {
                    syncs.Add(synchronization);
                }
            }
        }

        private static string Describe(object obj)
        {
            return obj == null ? "" : obj + "@" + obj.GetHashCode().ToString("X");
        }

        #region Properties

        public static IList Synchronizations
        {
            get
            {
                if (!SynchronizationActive)
                {
                    throw new InvalidOperationException("Transaction synchronization is not active");
                }
                ArrayList syncs = LogicalThreadContext.GetData(syncsDataSlotName) as ArrayList;
                if (syncs != null)
                {
                    object root = syncs.SyncRoot;
                    lock (root)
                    {
                        CollectionUtils.StableSortInPlace(syncs, syncComparer);
                    }
                    return ArrayList.ReadOnly(syncs);
                }
                else
                {
                    return ArrayList.ReadOnly(new ArrayList());
                }
            }
        }

        public static bool SynchronizationActive
        {
            get
            {
                IList syncs = LogicalThreadContext.GetData(syncsDataSlotName) as IList;
                return syncs != null;
            }
        }

        public static bool CurrentTransactionReadOnly
        {
            get
            {
                return LogicalThreadContext.GetData(currentTxReadOnlyDataSlotName) != null;
            }
            set
            {
                if (value)
                {
                    LogicalThreadContext.SetData(currentTxReadOnlyDataSlotName, true);
                }
                else
                {
                    LogicalThreadContext.FreeNamedDataSlot(currentTxReadOnlyDataSlotName);
                }

            }
        }

        public static string CurrentTransactionName
        {
            get
            {
                return LogicalThreadContext.GetData(currentTxNameDataSlotName) as string;
            }
            set
            {
                LogicalThreadContext.SetData(currentTxNameDataSlotName, value);
            }
        }

        public static bool ActualTransactionActive
        {
            get
            {
                return LogicalThreadContext.GetData(actualTxActiveDataSlotName) != null;
            }
            set
            {
                if (value)
                {
                    LogicalThreadContext.SetData(actualTxActiveDataSlotName, value);
                }
                else
                {
                    LogicalThreadContext.FreeNamedDataSlot(actualTxActiveDataSlotName);
                }
            }
        }

        public static IsolationLevel CurrentTransactionIsolationLevel
        {
            get
            {
                object data = LogicalThreadContext.GetData(currentTxIsolationLevelDataSlotName);
                if (data != null)
                {
                    return (IsolationLevel)data;
                }
                else
                {
                    return IsolationLevel.Unspecified;
                }
            }
            set
            {
                LogicalThreadContext.SetData(currentTxIsolationLevelDataSlotName, value);
            }
        }
        #endregion
    }
}
