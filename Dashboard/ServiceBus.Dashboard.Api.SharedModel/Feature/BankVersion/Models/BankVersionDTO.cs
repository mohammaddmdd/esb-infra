using System;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BankVersion.Models
{
    public class BankVersionDTO
    {
        public Guid Id { get; set; }
        public string Description { get; set; }
        public string Using_Version { get; set; }
        public string Bank_Name { get; set; }
        public DateTime? InsertDate { get; set; }
    }
}
