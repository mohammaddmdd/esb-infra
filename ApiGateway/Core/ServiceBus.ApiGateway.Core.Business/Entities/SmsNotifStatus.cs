using System;
using System.ComponentModel.DataAnnotations;


namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class SmsNotifStatus
    {
        public SmsNotifStatus()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();
        }

        [Key]
        public Guid Id { get; set; }
        public string RequestId { get; set; }
        public DateTime InsertDate { get; set; }
        public DateTime UpdateDate { get; set; }
        public string Zone { get; set; }
        public int ClientId { get; set; }
        public string MobileNumber { get; set; }
        public bool IsActiveSms { get; set; }
        public bool IsActiveNotif { get; set; }
    }
}
