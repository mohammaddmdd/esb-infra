using System;

namespace ServiceBus.Dashboard.Feature.Customers.Models
{
    public class CustomerDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime RegisterDate { get; set; }
        public bool IsEnabled { get; set; }
    }
}