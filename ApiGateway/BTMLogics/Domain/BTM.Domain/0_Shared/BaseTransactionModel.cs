using BTM.Domain.Transactions;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceBus.ApiGateway.BTM.Domain._0_Shared
{

    public class BaseModel
    {
        public DateTime InsertDate { get; set; } = DateTime.Now;
    }

    public class BaseTransactionSmallModel : BaseModel
    {
        [Key]
        public int Id { get; set; }
        public string TransactionId { get; set; }
        public bool IsSuccess { get; set; }
        [ForeignKey("TransactionId")]
        public virtual Transaction Transaction { get; set; }
        public TransactionKind TransactionType { get; set; }
        public ActiveMqQueueName? RequestZone { get; set; }
        public string DestinationZone { get; set; }
        public int RsCode { get; set; } = 0;
        public string Message { get; set; }
        public DateTime CreateDateTime { get; set; }
        public string RequestId { get; set; }
        public DateTime? BaseDateTime { get; set; }
        public string EndPointAddress { get; set; }
    }

    public class BaseTransactionModel : BaseTransactionSmallModel
    {
        public int FlowIndex { get; set; }
    }
}
