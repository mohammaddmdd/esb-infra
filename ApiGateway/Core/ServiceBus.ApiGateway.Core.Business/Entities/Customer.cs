using System;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class Customer : Entity
    {
        public Customer()
        {
            Clients = new List<Client>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime RegisterDate { get; set; }
        public bool Enabled { get; set; }
        public List<Client> Clients { get; set; }
    }
}