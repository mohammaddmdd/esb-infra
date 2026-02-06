using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.Models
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
        public ActiveMqQueueName RequestZone { get; set; }
        public int RsCode { get; set; } = 0;
        public string Message { get; set; }
        public DateTime CreateDateTime { get; set; }
        public string RequestId { get; set; }
        public Nullable<DateTime> BaseDateTime { get; set; }
    }

    public class BaseTransactionModel: BaseTransactionSmallModel
    {
        public int FlowIndex { get; set; }
    }
}
