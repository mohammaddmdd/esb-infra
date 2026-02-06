using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Infra.Config;

public class ApplicationSettings
{
	public int? MaxWorkerThreads { get; set; }
	public int? MinWorkerThreads { get; set; }
	public int? MinCompletionPortThreads { get; set; }
	public int? MaxCompletionPortThreads { get; set; }
}
