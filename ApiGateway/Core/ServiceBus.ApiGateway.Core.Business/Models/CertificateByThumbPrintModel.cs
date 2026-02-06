using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
	public class CertificateByThumbPrintModel
	{
		public string RequestId { get; set; }
		public string Thumbprint { get; set; }
		public string Zone { get; set; }
		public string EndpointId { get; set; }
		public bool IncludeClientCert { get; set; }
		public string ExtraKey { get; set; }
		public TimeSpan RequestTimeout { get; set; }

		public static CertificateByThumbPrintModel Set(DispatcherMessageHttpReq dispatcherMessage, string requestPath)
		{
			return new CertificateByThumbPrintModel
			{
				RequestId = dispatcherMessage.RequestId,
				Thumbprint = dispatcherMessage.EndPointThumbPrint,
				IncludeClientCert = dispatcherMessage.IncludeClientCert,
				ExtraKey = requestPath,
				EndpointId = dispatcherMessage.RequestEndPointId,
				Zone = dispatcherMessage.ExecuterZone == null ? dispatcherMessage.RequestZone?.QueueName : dispatcherMessage.ExecuterZone?.QueueName,
				RequestTimeout = dispatcherMessage.RequestTimeout
			};
		}
	}

	public class RequestEndpointThumbPrintModel
	{
		public byte[] Certificate { get; set; }
		public string CertificatePassword { get; set; }
	}


	public class QueueResponseThumbPrintModel : IQueueResponseModel
	{
		public bool IsSuccess { get; set; }
		public string Body { get; set; }
		public long ProxyResponseTime { get; set; }
		public long EsbResponseTime { get; set; }
		public QueueResponseState State { get; set; }
		public string ProxyIP { get; set; }
	}

}
