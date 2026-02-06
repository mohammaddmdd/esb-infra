using org.apache.zookeeper;
using org.apache.zookeeper.recipes.leader;
using Org.BouncyCastle.Crypto;
using Renci.SshNet.Security;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static org.apache.zookeeper.Watcher.Event;
using static org.apache.zookeeper.ZooDefs;

namespace ServiceBus.ApiGateway.Infra.Zookeeper;

public sealed class ZooKeeperClient : IDisposable
{
	private const string RootNode = "/leader-election";

	private readonly string _connectionString;
	private readonly int _sessionTimeout;

	private ZooKeeper _zookeeper;
	private LeaderElectionSupport? _leaderElection;
	ConnectionWatcher watcher = new ConnectionWatcher();

	public ZooKeeperClient(string connectionString, int sessionTimeout)
	{
		_connectionString = connectionString;
		_sessionTimeout = sessionTimeout;
	}

	public async Task SavePathValue(string path, string value, NodeType? nodeType = null, string nodeIp = null, bool overrride = false)
	{
		if (_zookeeper is null)
			_zookeeper = new ZooKeeper(_connectionString, _sessionTimeout, watcher);

		await watcher.WaitForConnectionAsync();

		path = PathFixer(path, nodeType, nodeIp);

		await AddOrUpdateAsync(path, value, overrride);
	}

	public async Task SaveAbsolutePathValue(string path, string value, bool overrride = false)
	{
		if (_zookeeper is null)
			_zookeeper = new ZooKeeper(_connectionString, _sessionTimeout, watcher);

		await watcher.WaitForConnectionAsync();

		try
		{
			path = AbsolutePathFixer(path);

			await AddOrUpdateAsync(path, value, overrride);
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
			throw;
		}
	}

	public async Task DeleteAbsolutePathValue(string path)
	{
		if (_zookeeper is null)
			_zookeeper = new ZooKeeper(_connectionString, _sessionTimeout, watcher);

		await watcher.WaitForConnectionAsync();

		await _zookeeper.deleteAsync(path);
	}

	public async Task<List<string>> GetConfigChilds(string configName)
	{
		if (_zookeeper is null)
			_zookeeper = new ZooKeeper(_connectionString, _sessionTimeout, watcher);

		await watcher.WaitForConnectionAsync();

		var childs = await _zookeeper.getChildrenAsync($"/{configName.Trim('/')}");
		return childs.Children;
	}

	public async Task<string> GetConfigValue(string configPath)
	{
		try
		{
			if (_zookeeper is null)
				_zookeeper = new ZooKeeper(_connectionString, _sessionTimeout, watcher);

			await watcher.WaitForConnectionAsync();

			var data = await _zookeeper.getDataAsync($"/{configPath.Trim('/')}");
			if (data != null)
				return System.Text.Encoding.UTF8.GetString(data.Data);
			return null;
		}
		catch (Exception ex)
		{
			return null;
		}
	}

	public async Task<bool> IsExists(string configName)
	{
		if (_zookeeper is null)
			_zookeeper = new ZooKeeper(_connectionString, _sessionTimeout, watcher);

		await watcher.WaitForConnectionAsync();

		return (await _zookeeper.existsAsync(configName)) != null;
	}

	public async Task<bool> CheckLeaderAsync(string hostName)
	{
		if (_leaderElection is null)
		{
			var watcher = new ConnectionWatcher();
			_zookeeper = new ZooKeeper(_connectionString, _sessionTimeout, watcher);

			await watcher.WaitForConnectionAsync();

			var ex = await _zookeeper.existsAsync(RootNode);
			if (ex is null)
				await _zookeeper.createAsync(RootNode, Array.Empty<byte>(), Ids.OPEN_ACL_UNSAFE, CreateMode.PERSISTENT);

			_leaderElection = new LeaderElectionSupport(_zookeeper, RootNode, hostName);
			await _leaderElection.start();
		}

		var leaderHostName = await _leaderElection.getLeaderHostName();
		return leaderHostName == hostName;
	}

	public void Dispose()
	{
		if (_leaderElection is not null)
			_leaderElection.stop().Wait();

		if (_zookeeper is not null)
			_zookeeper.closeAsync().Wait();
	}

	private sealed class ConnectionWatcher : Watcher
	{
		private readonly TaskCompletionSource _tcs = new();
		public Task WaitForConnectionAsync() => _tcs.Task;

		public override Task process(WatchedEvent @event)
		{
			try
			{
				if (@event.getState() is KeeperState.SyncConnected)
					_tcs.TrySetResult();
			}
			catch (Exception ex)
			{
			}

			return Task.CompletedTask;
		}
	}

	private async Task AddOrUpdateAsync(string path, string value, bool overrride)
	{
		var byteValue = Encoding.UTF8.GetBytes(value);
		if (await _zookeeper.existsAsync($"{path}") == null)
		{
			var splited = path.Split('/');
			string currentPath = "";
			for (int i = 1; i < splited.Length; i++)
			{
				currentPath += $"/{splited[i]}";
				var isExists = await _zookeeper.existsAsync($"{currentPath}");
				if (isExists is null)
				{
					if (i == splited.Length - 1)
						await _zookeeper.createAsync($"{currentPath}", byteValue, Ids.OPEN_ACL_UNSAFE, CreateMode.PERSISTENT);
					else
						await _zookeeper.createAsync($"{currentPath}", new byte[0], Ids.OPEN_ACL_UNSAFE, CreateMode.PERSISTENT);
				}
			}
		}
		else if (overrride)
			await _zookeeper.setDataAsync($"{path}", byteValue);
	}

	private string PathFixer(string path, NodeType? nodeType = null, string nodeIp = null)
		=> nodeType == null ?
		$"/GlobalConfig/{path.Trim('/').Replace(".", "/")}".Replace("[", ":").Replace("]", "") :
		$"/{nodeType}/{(nodeIp == null ? "default" : nodeIp)}/{path.Trim('/').Replace(".", "/")}".Replace("[", ":").Replace("]", "");

	private string AbsolutePathFixer(string path)
		=> $"/{path.Trim('/').Replace(".", "/")}".Replace("[", ":").Replace("]", "");
}
