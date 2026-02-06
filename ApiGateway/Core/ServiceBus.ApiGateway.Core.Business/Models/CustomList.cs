using System;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Collections.Generic;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.TransactionStorageTemporary;
using System.Linq;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class CustomList<T> : List<T>
    {
        public CustomList(IEnumerable<T> list) : base(list)
        {
        }
        public CustomList()
        {
        }
        private DispatcherMessage dispatcherMessage;
        private readonly TransactionStorageTemporaryManager transactionStorageTemporaryManager;

        public CustomList(DispatcherMessage _dispatcherMessage, TransactionStorageTemporaryManager transactionStorageTemporaryManager)
        {
            dispatcherMessage = _dispatcherMessage;
            this.transactionStorageTemporaryManager = transactionStorageTemporaryManager;
        }
        public new void Add(T item)
        {
            string trxid = string.Empty;
            if (item is Transaction tran && dispatcherMessage != null)
            {
                tran.SenderNodeKey = dispatcherMessage.RequestNodeKey;
                tran.RequestZone = dispatcherMessage.RequestZones.Count - 1 >= dispatcherMessage.MediatorIndex ? dispatcherMessage.RequestZones[dispatcherMessage.MediatorIndex] : QueueExecutorZoneManager.Get(Enums.ActiveMqQueueName.Mz);
                tran.SkipFailedReverse = dispatcherMessage.SkipFailedReverse;
                tran.Irreversible = dispatcherMessage.Irreversible;
                tran.PaymentTimeout = dispatcherMessage.PaymentTimeout;
                tran.CreateDateTime = DateTime.Now;
                tran.RequestId = dispatcherMessage.RequestId;
                if (!string.IsNullOrWhiteSpace(dispatcherMessage.TransactionId) && tran.TransactionObject != null)
                {
                    var gettran = dispatcherMessage.GetTransactionIdVer02().Result;
                    (tran.TransactionObject as TransactionObject).RequestTransactionId = gettran?.RequestTransactionId;
                }

                //(tran.TransactionObject as TransactionObject).EndPointAddress = (new Uri(dispatcherMessage.EndPointModel.EndPointUri)).GetLeftPart(UriPartial.Authority);
                if (tran.TransactionObject != null)
                {
                    if (SystemSettings.DispatcherOptions.AllowMock && dispatcherMessage.UseSimulator())
                        (tran.TransactionObject as TransactionObject).EndPointAddress = SystemSettings.DispatcherOptions.SimulatorUrl + new Uri(dispatcherMessage.EndPointModel.EndPointUri).PathAndQuery;
                    else
                        (tran.TransactionObject as TransactionObject).EndPointAddress = dispatcherMessage.EndPointModel.EndPointUri;


                }//if (dispatcherMessage.IsSameSession)
                //    tran.DataKind = item.DataKind;
                trxid = tran.TransactionId;
            }
            if (dispatcherMessage.IsSameSession)
                dispatcherMessage.SameSessionTrxIndexes.Add(base.Count);

            base.Add(item);

            transactionStorageTemporaryManager.InsertTransaction(
                new ContradictionTransactionHeader(
                    dispatcherMessage.TransactionId,
                    dispatcherMessage.ClientId,
                    dispatcherMessage.RequestZone,
                    dispatcherMessage.RequestResponse.RequestUrl,
                    dispatcherMessage.RequestResponse.Module.Id,
                    dispatcherMessage.RequestResponse.Module.RequestModuleApi.Id,
                    DateTime.Now,
                    dispatcherMessage.RequestNodeKey,
                    this.Select(m => (object)m).ToList()),
                trxid);
        }

        public void BaseAdd(T input)
        {
            base.Add(input);
        }
    }
}
