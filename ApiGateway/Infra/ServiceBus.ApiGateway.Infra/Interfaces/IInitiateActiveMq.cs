using Apache.NMS;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace ServiceBus.ApiGateway.Infra.Interfaces
{
	public interface IInitiateActiveMq
	{
		void Init();
		void Release();

		IReadOnlyCollection<string> ConsumerQueueNames { get; }
	}
}
