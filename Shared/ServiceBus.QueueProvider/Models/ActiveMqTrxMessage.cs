using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Infra.TransactionStorageTemporary;
using System.Collections.Generic;
using System.Linq;

namespace ServiceBus.QueueProvider.Models
{
    public sealed class ActiveMqTrxMessage : ActiveMqBaseMessageInternal, IQueueTrxMessage
    {
        public string TransactionId { get; set; }
        public int Index { get; set; }
        public QueueExecutorZone RequestZone { get; set; }
        public int RsCode { get; set; }
        public bool SkipFailedReverse { get; set; }
        public bool Irreversible { get; set; }
        public int PaymentTimeout { get; set; }
        public bool IsAllSubTrxSuccess { get; set; }
        public int? State { get; set; }
        public bool? BtsCall { get; set; } = false;
        public DateTime IssueDate { get; set; } 

        public static IQueueTrxMessage Set(Transaction model, string datetimeFormat = "")
        {
            if (model == null)
                return null;

            return new ActiveMqTrxMessage
            {
                DataKind = model.DataKind,
                DataKindName = model.DataKindName,
                TransactionId = model.TransactionId,
                ClientId = model.ClientId,
                Index = model.Index,
                RequestZone = model.RequestZone,
                RequestId = model.RequestId,
                RsCode = model.RsCode,
                CreateDateTime = model.CreateDateTime,
                SkipFailedReverse = model.SkipFailedReverse,
                Irreversible = model.Irreversible,
                PaymentTimeout = model.PaymentTimeout,
                ExtraData = model.ExtraData,
                IsAllSubTrxSuccess = model.IsAllSubTrxSuccess,
                State = model.State,
                MessageBody = model.TransactionObject.ToJsonWithSafeTime(datetimeFormat),
                SenderNodeKey = model.SenderNodeKey,
                IssueDate = DateTime.Now

            };
        }

        public static IQueueTrxMessage Set(RedisContradictionTransaction model, string datetimeFormat = "")
        {
            if (model == null)
                return null;

            return new ActiveMqTrxMessage
            {
                DataKind = model.DataKind,
                DataKindName = model.DataKindName,
                TransactionId = model.TransactionId,
                ClientId = model.ClientId,
                Index = model.Index,
                RequestZone = model.RequestZone,
                RequestId = model.RequestId,
                RsCode = model.RsCode,
                CreateDateTime = model.CreateDateTime,
                SkipFailedReverse = model.SkipFailedReverse,
                Irreversible = model.Irreversible,
                PaymentTimeout = model.PaymentTimeout,
                ExtraData = model.ExtraData,
                IsAllSubTrxSuccess = model.IsAllSubTrxSuccess,
                State = model.State,
                MessageBody = model.TransactionObject.ToJsonWithSafeTime(datetimeFormat),
                SenderNodeKey = model.SenderNodeKey,
                IssueDate = DateTime.Now
            };
        }

        public static IList<IQueueTrxMessage> Set(IList<Transaction> models, string datetimeFormat = "")
        {
            return models?.Select(model => Set(model, datetimeFormat)).ToList();
        }

        public static IList<IQueueTrxMessage> Set(IList<RedisContradictionTransaction> models, string datetimeFormat = "")
        {
            return models?.Select(model => Set(model, datetimeFormat)).ToList();
        }

        public static IList<IQueueTrxMessage> Set(ContratictionTransactionHeaderDeserializer model, string datetimeFormat = "")
        {
            if (model == null)
                return null;

            return new List<IQueueTrxMessage>
            {
                new ActiveMqTrxMessage
                {
                    DataKind = (int)TransactionKind.RedisContradiction,
                    DataKindName = TransactionKind.RedisContradiction.ToString(),
                    TransactionId = model.TransactionId,
                    ClientId = model.ClientId,
                    Index = 0,
                    RequestZone = model.EsbRequestZone,
                    RequestId = model.Transactions.FirstOrDefault().RequestId,
                    RsCode = 1,
                    CreateDateTime = model.InsertDateTime,
                    SkipFailedReverse = false,
                    Irreversible = false,
                    PaymentTimeout = 0,
                    ExtraData = null,
                    IsAllSubTrxSuccess = false,
                    State = 0,
                    MessageBody = model.ToJsonWithSafeTime(datetimeFormat),
                    SenderNodeKey = model.NodeKey,
                }
            };
        }
    }
}
