using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class InfraAppSettingValue
    {
        public InfraAppSettingValue()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();
        }

        public Guid Id { get; set; }
        public string Bank_Name { get; set; }
        public string Value { get; set; }
        public string Node_Key { get; set; }
        public DateTime? InsertDate { get; set; }
        public Guid InfraAppSettingId { get; set; }
        public InfraAppSetting InfraAppSetting { get; set; }
        public bool IsEnabled { get; set; }
    }
}
