using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Spring.Collections;

namespace ServiceBus.ApiGateway.BTM.Models
{
    public class FailedReverseJobInfo: BaseModel
    {
        [Key]
        public int Id { get; set; }
        public string TransactionId { get; set; }
        public int RetryCount { get; set; }
        public DateTime CreateDateTime { get; set; }
        public Nullable<int> ModuleId { get; set; }
        public Nullable<int> ModuleApiId { get; set; }
        public string EsbRequestZone { get; set; }
        public string RequestUrl { get; set; }
        public string RequestId { get; set; }
        public FailedReverseStatus Status { get; set; }

        public static FailedReverseJobInfo Set(ReverseJobInfo dbModel, FailedReverseStatus status)
        {
            if (dbModel == null)
                return null;
            return new FailedReverseJobInfo
            {
                TransactionId = dbModel.TransactionId,
                RetryCount = dbModel.RetryCount,
                CreateDateTime = dbModel.CreateDateTime,
                ModuleApiId = dbModel.ModuleApiId,
                ModuleId = dbModel.ModuleId,
                EsbRequestZone = dbModel.EsbRequestZone,
                RequestUrl = dbModel.RequestUrl,
                RequestId = dbModel.RequestId,
                Status = status
            };
        }
    }
}
