using System;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.ModuleApis.Models
{
    public class ApiInputOutputTypeDTO
    {
        public Guid Guid { get; set; }
        public int ModuleApiId { get; set; }
        public Guid BankId { get; set; }
        public string Description { get; set; }
        public string Cs { get; set; }
        public byte[] Dll { get; set; }
        public string BankName { get; set; }
        public bool IsOutput { get; set; }
        public bool IsActive { get; set; }
    }
}