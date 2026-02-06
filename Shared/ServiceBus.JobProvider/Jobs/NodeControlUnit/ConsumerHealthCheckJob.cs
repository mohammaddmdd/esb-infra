using Microsoft.Extensions.Logging;
using Quartz;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.ApiGateway.Infra.NodeControlUnit.Analytics;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace ServiceBus.JobProvider.Jobs.NodeControlUnit;

public class HealthCheckConsumersJob : JobBase
{
	private readonly ILogger<HealthCheckConsumersJob> logger;
	private readonly NodeControlManager nodeControlManager;
	private readonly QueueConfiguration queueConfiguration;

	public HealthCheckConsumersJob(
		ILogger<HealthCheckConsumersJob> logger,
		NodeControlManager nodeControlManager,
		JobManager jobManager,
		QueueConfiguration queueConfiguration
		) : base(jobManager)
	{
		this.logger = logger;
		this.nodeControlManager = nodeControlManager;
		this.queueConfiguration = queueConfiguration;
	}

	public override async Task ExecuteActionAsync(IJobExecutionContext context)
	{
		try
		{
			var nodeDetail = nodeControlManager.GetNodeDetail();
			List<(bool state, string queue)> result = new();
			foreach (var jolokia in queueConfiguration.Jolokia)
				result.AddRange(await HasExistsConsumerOnQueueInCurrentNode(jolokia, nodeDetail));

			var queuegroup = result.GroupBy(m => m.queue);
			foreach (var group in queuegroup)
				if (group.Count() > 0 && group.All(m => !m.state))
					logger.LogError($"lost consumer connection on queue: ({group.Key}) in node: ({nodeDetail.PcName}).");
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "exception in HealthCheckConsumersJob");
		}
	}

	private async Task<List<(bool state, string queue)>> HasExistsConsumerOnQueueInCurrentNode(KeyValuePair<string, JolokiaDto> jolokia, NodeDetailDto nodeDetail)
	{
		List<(bool state, string queue)> results = new List<(bool state, string queue)>();

		var jolokiaRes = await CallJolokiaApi<BrokerInformationResponse>(JolokiaRequestType.BrokerDetail, jolokia.Key, jolokia.Value.Url, jolokia.Value.Username, jolokia.Value.Password);
		if (jolokiaRes.status == 200)
		{
			foreach (var queue in nodeControlManager.ConsumersQueueNames)
			{
				Regex regex = new Regex($"clientid=([^,]+)(?=.*destinationname={queue.ToLower()})");
				var matches = jolokiaRes.value.QueueSubscribers
					.Where(m =>
					{
						var ma = regex.Match(m.objectName.ToLower().Replace("id_", ""));
						return ma.Success && ma.Groups[1].Value.StartsWith(nodeDetail.PcName.ToLower());
					});

				if (matches.Any())
				{
					var jolokiaSendMessage = await CallJolokiaApi<SendMessageResponse>(JolokiaRequestType.SendHealthCheck, jolokia.Key, jolokia.Value.Url, jolokia.Value.Username, jolokia.Value.Password, queue);
					results.Add((true, queue));
				}
				else
					results.Add((false, queue));
			}
		}
		else
			throw new Exception($"Failed to get broker information for {jolokia.Key} at {jolokia.Value.Url} with status code {jolokiaRes.status}.");

		return results;
	}

	private async Task<T> CallJolokiaApi<T>(JolokiaRequestType requestType, string broker, string url, string username, string password, string queuename = null)
	{
		//ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;
		ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;
		var socketHandler = new SocketsHttpHandler
		{
			SslOptions =
			{
				//EnabledSslProtocols =SslProtocols.Tls12 | SslProtocols.Tls13,
				RemoteCertificateValidationCallback = (sender, cert, chain, errors) => true,
			}
		};

		using (var client = new HttpClient(socketHandler))
		{
			client.DefaultRequestHeaders.Authorization =
			new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}")));

			StringContent jsonBody = requestType switch
			{
				JolokiaRequestType.BrokerDetail => new(JsonSerializer.Serialize(new
				{
					type = "read",
					mbean = $"org.apache.activemq:type=Broker,brokerName={broker}"
				})),
				JolokiaRequestType.SendHealthCheck => new(JsonSerializer.Serialize(new
				{
					type = "exec",
					mbean = $"org.apache.activemq:type=Broker,brokerName={broker},destinationType=Queue,destinationName={queuename}",
					operation = "sendTextMessage(java.util.Map,java.lang.String)",
					arguments = new object[]
					{
						new{ IsHealthCheck = "true", JMSCorrelationID = $"CHC-{Guid.NewGuid()}" },
						"Hello from Jolokia!"
					}
				})),
			};

			var response = await client.PostAsync(url, jsonBody);
			response.EnsureSuccessStatusCode();

			var jolokiaRes = await response.Content.ReadAsStringAsync();

			return JsonSerializer.Deserialize<T>(jolokiaRes, new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			}) ?? throw new JsonException("Failed to deserialize Jolokia response.");
		}
	}

	private enum JolokiaRequestType
	{
		BrokerDetail,
		SendHealthCheck
	}
}


file class SendMessageResponse
{
	public Request request { get; set; }
	public string value { get; set; }
	public int timestamp { get; set; }
	public int status { get; set; }
}

file class ConsumerCountResponse
{
	public Request request { get; set; }
	public int value { get; set; }
	public int timestamp { get; set; }
	public int status { get; set; }
}


file class BrokerInformationResponse
{
	public Request request { get; set; }
	public BrokerInfo value { get; set; }
	public int timestamp { get; set; }
	public int status { get; set; }
}


file class Request
{
	public string mbean { get; set; }
	public string attribute { get; set; }
	public string type { get; set; }
	public object[] arguments { get; set; }
	public string operation { get; set; }
}

public class BrokerInfo
{
	public bool StatisticsEnabled { get; set; }
	public object[] TemporaryQueueSubscribers { get; set; }
	public int TotalConnectionsCount { get; set; }
	public int TotalMessageCount { get; set; }
	public int TempPercentUsage { get; set; }
	public int MemoryPercentUsage { get; set; }
	public Transportconnectors TransportConnectors { get; set; }
	public object[] InactiveDurableTopicSubscribers { get; set; }
	public long StoreLimit { get; set; }
	public int TotalProducerCount { get; set; }
	public object[] TopicProducers { get; set; }
	public int CurrentConnectionsCount { get; set; }
	public object[] QueueProducers { get; set; }
	public Jmsjobscheduler JMSJobScheduler { get; set; }
	public string VMURL { get; set; }
	public long UptimeMillis { get; set; }
	public object[] TemporaryTopicProducers { get; set; }
	public object[] TemporaryQueueProducers { get; set; }
	public int TotalDequeueCount { get; set; }
	public Topic[] Topics { get; set; }
	public object[] DurableTopicSubscribers { get; set; }
	public int JobSchedulerStorePercentUsage { get; set; }
	public string Uptime { get; set; }
	public Queuesubscriber[] QueueSubscribers { get; set; }
	public string BrokerId { get; set; }
	public int AverageMessageSize { get; set; }
	public string DataDirectory { get; set; }
	public bool Persistent { get; set; }
	public Topicsubscriber[] TopicSubscribers { get; set; }
	public string BrokerVersion { get; set; }
	public object[] TemporaryQueues { get; set; }
	public string BrokerName { get; set; }
	public int MemoryLimit { get; set; }
	public int MinMessageSize { get; set; }
	public bool Slave { get; set; }
	public Dynamicdestinationproducer[] DynamicDestinationProducers { get; set; }
	public int TotalEnqueueCount { get; set; }
	public long TempLimit { get; set; }
	public object[] TemporaryTopicSubscribers { get; set; }
	public object[] TemporaryTopics { get; set; }
	public int JobSchedulerStoreLimit { get; set; }
	public Queue[] Queues { get; set; }
	public int TotalConsumerCount { get; set; }
	public int StorePercentUsage { get; set; }
	public int MaxMessageSize { get; set; }
}

public class Transportconnectors
{
	public string openwire { get; set; }
	public string network { get; set; }
}

public class Jmsjobscheduler
{
	public string objectName { get; set; }
}

public class Topic
{
	public string objectName { get; set; }
}

public class Queuesubscriber
{
	public string objectName { get; set; }
}

public class Topicsubscriber
{
	public string objectName { get; set; }
}

public class Dynamicdestinationproducer
{
	public string objectName { get; set; }
}

public class Queue
{
	public string objectName { get; set; }
}
