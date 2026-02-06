using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
	public class BankVersion
    {
		public BankVersion()
		{
			if (Id == Guid.Empty)
				Id = Guid.NewGuid();
		}

		public Guid Id { get; set; }
		public string Description { get; set; }
        public long Using_Version { get; set; }
        public string Bank_Name { get; set; }
        public DateTime? InsertDate { get; set; }
	}
}
