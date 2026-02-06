using System;

namespace ServiceBus.Dashboard.Feature.Banks.Models
{
    public class BankDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateTime RegisterDate { get; set; }
    }
}