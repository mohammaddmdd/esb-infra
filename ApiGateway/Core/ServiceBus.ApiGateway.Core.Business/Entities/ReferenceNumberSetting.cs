using System;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class ReferenceNumberSetting
    {
        public ReferenceNumberSetting()
        {            
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();
        }

        public Guid Id { get; set; }

        public string Name { get; set; }

        public long? Lastnumber { get; set; }

        public int ReserveCount { get; set; }

        public long? StartNumber { get; set; }

        public long? EndNumber { get; set; }

        public int Seed { get; set; }       

        public string Description { get; set; }

        public bool IsActive { get; set; }

        public DateTime LastUpdate { get; set; }               
    }
}
