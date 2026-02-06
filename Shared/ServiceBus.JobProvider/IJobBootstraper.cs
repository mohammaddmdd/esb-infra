using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.JobProvider;

public interface IJobBootstrapper
{
	void Wireup();
}
