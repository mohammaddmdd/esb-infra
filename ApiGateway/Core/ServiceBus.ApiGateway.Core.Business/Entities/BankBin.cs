using System;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class BankBin
    {
        public BankBin()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();
        }

        public Guid Id { get; set; }
        public int Bin { get; set; }
        public string FaName { get; set; }
        public string EnName { get; set; }
    }
}
