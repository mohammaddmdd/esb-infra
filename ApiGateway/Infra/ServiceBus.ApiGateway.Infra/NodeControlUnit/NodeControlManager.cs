using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Infra.Interfaces;
using ServiceBus.ApiGateway.Infra.NodeControlUnit.Analytics;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Threading.Tasks;
using DotNet.Extensions.Configuration.Zookeeper;
using System.Collections.ObjectModel;
using Apache.NMS;

namespace ServiceBus.ApiGateway.Infra.NodeControlUnit;

public class NodeControlManager
{
	private NodeDetailDto nodeDetail;
	private (NodeType nodeType, QueueExecutorZone zone, string appVersion) nodeInfo;
	private IInitiateActiveMq initiateActiveMq;
	private readonly IServiceProvider serviceProvider;
	public readonly ILogger<NodeControlManager> logger;
	private NodeControlUnitConfiguration nodeControlUnitConfiguration;
	private object lockObj = new object();
	private readonly IAppSettingHandler _appSettingHandler;
	private Dictionary<string, ConcurrentStack<bool>> stacks = new Dictionary<string, ConcurrentStack<bool>>();
	private string instance = null;

	public IReadOnlyCollection<string> ConsumersQueueNames => initiateActiveMq.ConsumerQueueNames;
	public NodeControlManager(IServiceProvider _serviceProvider, ILogger<NodeControlManager> logger, IAppSettingHandler appSettingHandler)
	{
		serviceProvider = _serviceProvider;
		this.logger = logger;
		_appSettingHandler = appSettingHandler;
	}
	public NodeControlManager()
	{

	}

	public void InitNode(
		NodeType nodeType,
		QueueExecutorZone zone,
		string appVersion,
		NodeControlUnitConfiguration controlUnitConfiguration,
		IInitiateActiveMq _initiateActiveMq)
	{
		var args = Environment.GetCommandLineArgs();
		instance = args.GetInstanceName();
		this.nodeControlUnitConfiguration = controlUnitConfiguration;
		initiateActiveMq = _initiateActiveMq;
		nodeInfo = (nodeType, zone, appVersion);
		nodeDetail = new NodeDetailDto
		{
			NodeKey = GetNodeKey(nodeType, zone, appVersion),
			AppVersion = appVersion,
			NodeType = nodeType,
			Ip = GetIpAddress(),
			OsName = GetOsName(),
			OsVersion = GetOsVersion(),
			PcName = GetPcName(),
			Zone = zone,
			StartProcessingDateTime = DateTime.Now,
			WebServerSiteName = controlUnitConfiguration.WebServerSiteName,
			ServerUsername = controlUnitConfiguration.ServerUsername,
			ServerPassword = controlUnitConfiguration.ServerPassword,
		};

		logger.LogDebug($"init node control of key: {nodeDetail.NodeKey}", nodeDetail);
	}

	public string GetNodeKey(NodeType nodeType, QueueExecutorZone zone, string appVersion)
		=> $"{nodeType}{(string.IsNullOrWhiteSpace(appVersion) ? "" : $":{appVersion}")}-{zone.QueueName}-{GetIpAddress()}{(string.IsNullOrWhiteSpace(instance) ? "" : $"-{instance}")}";

	public string GetNodeKey()
	   => $"{nodeInfo.nodeType}{(string.IsNullOrWhiteSpace(nodeInfo.appVersion) ? "" : $":{nodeInfo.appVersion}")}-{nodeInfo.zone.QueueName}-{GetIpAddress()}{(string.IsNullOrWhiteSpace(instance) ? "" : $"-{instance}")}";

	public (NodeType nodeType, QueueExecutorZone zone, string appVersion) GetNodeInfo()
		=> nodeInfo;

	public string GetOsName()
		=> Environment.OSVersion.Platform.ToString();
	public string GetOsVersion()
		=> Environment.OSVersion.VersionString;
	public string GetPcName()
		=> Environment.MachineName;

	public string GetIpAddress()
	{
		try
		{
			var kuberMode = Environment.GetEnvironmentVariable("KUBERNETES_SERVICE_HOST", EnvironmentVariableTarget.Machine);
			if (string.IsNullOrWhiteSpace(kuberMode))
				kuberMode = Environment.GetEnvironmentVariable("KUBERNETES_SERVICE_HOST");

			if (!string.IsNullOrWhiteSpace(kuberMode))
			{
				var podName = Environment.GetEnvironmentVariable("HOSTNAME", EnvironmentVariableTarget.Machine);
				if (string.IsNullOrWhiteSpace(podName))
					podName = Environment.GetEnvironmentVariable("HOSTNAME");

				return podName.Split('-').LastOrDefault();
			}
			else
			{
				var host = Dns.GetHostEntry(Dns.GetHostName());
				foreach (var ip in host.AddressList)
				{
					if (ip.AddressFamily == AddressFamily.InterNetwork)
					{
						return ip.ToString();
					}
				}
			}
			return null;
		}
		catch { return null; }

	}

	public long GetRamUsage()
	{
		Process proc = Process.GetCurrentProcess();
		return proc.PrivateMemorySize64;
	}

	public async ValueTask<long> GetCpuUsage()
	{
		try
		{
			var startTime = DateTime.Now;
			var startCpuUsage = Process.GetCurrentProcess().TotalProcessorTime;
			await Task.Delay(500);

			var endTime = DateTime.Now;
			var endCpuUsage = Process.GetCurrentProcess().TotalProcessorTime;
			var cpuUsedMs = (endCpuUsage - startCpuUsage).TotalMilliseconds;
			var totalMsPassed = (endTime - startTime).TotalMilliseconds;
			var cpuUsageTotal = cpuUsedMs / (Environment.ProcessorCount * totalMsPassed);

			return Convert.ToInt64(Math.Round(cpuUsageTotal * 100));
		}
		catch { return 0; }
	}

	public void RegisterCounter(ConcurrentStack<bool> inputStack, RequestType requestType, string requestKey)
	{
		if (!nodeControlUnitConfiguration.AnalyticsLogEnabled)
		{
			logger.LogDebug($"Analytics Log Not Enabled ");
			return;
		}

		requestKey = FixRequestKey(requestKey);
		RequestDetailDto model;
		lock (lockObj)
		{
			if (stacks.ContainsKey(requestKey))
			{
				logger.LogDebug($"RegisterCounter find requestkey({requestKey}) stacks item - recreated");
				stacks.Remove(requestKey);
			}

			if (nodeDetail.Requests.TryGetValue(requestKey, out model))
			{
				inputStack.Clear();
				nodeDetail.Requests.TryUpdate(requestKey, model with { TotalProcessedRequestCount = 0, ProcessingRequestCountStack = inputStack }, model);

				logger.LogDebug($"RegisterCounter find requestkey({requestKey}) request item - recreated");
			}
			else
			{
				nodeDetail.Requests.TryAdd(requestKey, new RequestDetailDto
				{
					RequestKey = requestKey,
					RequestType = requestType,
					TotalProcessedRequestCount = 0,
					ProcessingRequestCountStack = inputStack
				});

				logger.LogDebug($"RegisterCounter not find requestkey({requestKey}) request item - created");
			}
		}
	}

	/// <summary>
	/// بهتر است از اوورلود دیگری استفاده شود و استک به این متد پاس داده شود
	/// </summary>
	/// <param name="requestKey"></param>
	/// <param name="count"></param>
	public void RegisterCounter(RequestType requestType, string requestKey)
	{
		if (!nodeControlUnitConfiguration.AnalyticsLogEnabled)
		{
			logger.LogDebug($"Analytics Log Not Enabled ");
			return;
		}

		requestKey = FixRequestKey(requestKey);
		logger.LogDebug($"RegisterCounter create new stack (internal) requestkey({requestKey})");
		RegisterCounter(new ConcurrentStack<bool>(), requestType, requestKey);
	}

	public void IncreaseRequestCount(ConcurrentStack<bool> inputStack, string requestKey, int count = 1)
	{
		if (!nodeControlUnitConfiguration.AnalyticsLogEnabled) return;

		try
		{
			requestKey = FixRequestKey(requestKey);

			if (inputStack is null)
			{
				nodeDetail.Requests.TryGetValue(requestKey, out RequestDetailDto model);
				inputStack = model.ProcessingRequestCountStack;

				if (inputStack is null)
				{
					inputStack = stacks[requestKey];
					if (inputStack is null)
					{
						logger.LogError($"IncreaseRequestCount: {requestKey} count: {count} STACK IS NULL");
						return;
					}
				}
			}

			for (int i = 0; i < count; i++)
				inputStack.Push(false);

			//logger.LogInformation($"IncreaseRequestCount: {requestKey} count: {count}");
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "error in IncreaseRequestCount");
		}
	}

	/// <summary>
	/// بهتر است از اوورلود دیگری استفاده شود و استک به این متد پاس داده شود
	/// در صورتی که از این متد استفاده شود باید از متد رجیستر متناظر استفاده شود
	/// </summary>
	/// <param name="requestKey"></param>
	/// <param name="count"></param>
	public void IncreaseRequestCount(string requestKey, int count = 1)
		=> IncreaseRequestCount(null, requestKey, count);

	public void DecreaseRequestCount(ConcurrentStack<bool> inputStack, string requestKey, int count = 1)
	{
		if (!nodeControlUnitConfiguration.AnalyticsLogEnabled) return;

		try
		{
			requestKey = FixRequestKey(requestKey);

			if (inputStack is null)
			{
				nodeDetail.Requests.TryGetValue(requestKey, out RequestDetailDto model);
				inputStack = model.ProcessingRequestCountStack;

				if (inputStack is null)
				{
					inputStack = stacks[requestKey];
					if (inputStack is null)
					{
						logger.LogError($"DecreaseRequestCount: {requestKey} count: {count} STACK IS NULL");
						return;
					}
				}
			}

			bool tryToPop = true;
			for (int i = 0; i < count; i++)
				inputStack.TryPop(out tryToPop);

			if (!tryToPop)
				inputStack.TryPop(out tryToPop);
			else if (!tryToPop)
				inputStack.TryPop(out tryToPop);
			else if (!tryToPop)
				inputStack.TryPop(out tryToPop);

			//logger.LogInformation($"DecreaseRequestCount: {requestKey} count: {count}");

			//requestKey = requestKey.Split("?")[0];
			//if (nodeDetail.Requests.TryGetValue(requestKey, out var model))
			//    nodeDetail.Requests[requestKey] = model with
			//    {
			//        TotalProcessedRequestCount = model.TotalProcessedRequestCount + count,
			//    };
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "error in DecreaseRequestCount");
		}
	}

	/// <summary>
	/// بهتر است از اوورلود دیگری استفاده شود و استک به این متد پاس داده شود
	/// در صورتی که از این متد استفاده شود باید از متد رجیستر متناظر استفاده شود
	/// </summary>
	/// <param name="requestKey"></param>
	/// <param name="count"></param>
	public void DecreaseRequestCount(string requestKey, int count = 1)
		=> DecreaseRequestCount(null, requestKey, count);

	public async void UpdateProcessingLockState(bool isLocked)
	{
		if (!nodeControlUnitConfiguration.AnalyticsLogEnabled) return;

		try
		{
			if (isLocked)
			{
				if (nodeDetail.NodeType == NodeType.Esb && serviceProvider is not null)
				{
					//var service = serviceProvider.GetService<EsbAsyncRequestWorker>();
					//service.ReleaseConsumer();
					var _requestWorker = serviceProvider.GetService<IRequestWorker>();
					_requestWorker.ReleaseConsumer();
				}
				initiateActiveMq.Release();
				logger.LogInformation("UpdateProcessingLockState to locked");
			}
			else
			{
				initiateActiveMq.Init();
				if (nodeDetail.NodeType == NodeType.Esb && serviceProvider is not null)
				{
					//var service = serviceProvider.GetService<EsbAsyncRequestWorker>();
					//service.ReleaseConsumer();
					var _requestWorker = serviceProvider.GetService<IRequestWorker>();
					await _requestWorker.ExecuteAsync();
				}

				logger.LogInformation("UpdateProcessingLockState to unlocked");
			}

			nodeDetail.ProcessingLocked = isLocked;
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "error in UpdateProcessingLockState");
		}
	}

	public async void SetLastUpdateSettingDateTime()
	{
		if (!nodeControlUnitConfiguration.AnalyticsLogEnabled) return;

		try
		{
			nodeDetail.LastSettingUpdateDateTime = DateTime.Now;
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "error in UpdateLastSettingDateTime");
		}
	}

	public bool IsProcessingLocked()
		=> nodeControlUnitConfiguration.AnalyticsLogEnabled ? nodeDetail.ProcessingLocked : false;

	public void AddOption(string key, string value)
	{
		if (nodeDetail.Options.TryGetValue(key, out _))
			nodeDetail.Options[key] = value;
		else
			nodeDetail.Options.Add(key, value);
	}

	public void RemoveOption(string key)
	{
		nodeDetail.Options.Remove(key, out _);
	}

	public async void UpdateUsage()
	{
		//nodeDetail.CpuUsage = await GetCpuUsage();
		//nodeDetail.RamUsage = GetRamUsage();
		//nodeDetail.DiskUsage = 0;
		nodeDetail.LastUpdateDateTime = DateTime.Now;
	}

	public NodeDetailDto GetNodeDetail()
	{
		foreach (var item in nodeDetail.Requests)
			item.Value.ProcessingRequestCount = item.Value.ProcessingRequestCountStack.Count;

		return nodeDetail;
	}

	private string FixRequestKey(string input)
	{
		var fix = input.Split("?")[0];
		fix = fix.Replace("queue://", "");
		return fix;
	}

	public void UpdateInfraAppSettings()
	{
		_appSettingHandler.Update(nodeInfo.appVersion, GetIpAddress());

		SetLastUpdateSettingDateTime();
	}
}
