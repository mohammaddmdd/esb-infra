using Microsoft.Extensions.Configuration;
using org.apache.zookeeper;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Net;

namespace DotNet.Extensions.Configuration.Zookeeper
{
	/// <summary>
	/// Extension methods for adding <see cref="ZookeeperConfigurationProvider"/>.
	/// </summary>
	public static class ZookeeperConfigurationExtensions
	{
		/// <summary>
		/// use zookeeper as configuration source
		/// </summary>
		/// <param name="builder">ConfigurationBuilder</param>
		/// <param name="connectionString">the zookeeper connection string</param>
		/// <param name="rootPath">the zookeeper node path which you want to read it's sub node as key-value</param>
		/// <param name="timeout">zookeeper session timeout in millsecond</param>
		/// <param name="authInfo">authentication information to access keys on ZK</param>
		public static IConfigurationBuilder AddZookeeper(this IConfigurationBuilder builder,
			string connectionString, string rootPath, int timeout, AuthData authInfo = null)
		{
			return AddZookeeper(builder, connectionString, rootPath, timeout, new List<AuthData>() { authInfo });
		}

		/// <summary>
		/// use zookeeper as configuration source
		/// </summary>
		/// <param name="builder">ConfigurationBuilder</param>
		/// <param name="connectionString">the zookeeper connection string</param>
		/// <param name="rootPath">the zookeeper node path which you want to read it's sub node as key-value</param>
		/// <param name="timeout">zookeeper session timeout in millsecond</param>
		/// <param name="authInfo">authentication information to access keys on ZK</param>
		public static IConfigurationBuilder AddZookeeper(this IConfigurationBuilder builder,
		string connectionString, string rootPath, int timeout, List<AuthData> authInfo = null)
		{
			if (builder == null)
			{
				throw new ArgumentNullException(nameof(builder));
			}
			if (string.IsNullOrEmpty(connectionString))
			{
				throw new ArgumentNullException(nameof(connectionString));
			}
			if (string.IsNullOrEmpty(rootPath))
			{
				throw new ArgumentNullException(nameof(rootPath));
			}

			builder.AddZookeeper(option =>
			{
				option.ConnectionString = connectionString;
				option.RootPath = rootPath;
				option.SessionTimeout = timeout;
				option.AuthInfo = authInfo;
			});

			return builder;
		}

		/// <summary>
		/// Adds a zookeeper configuration source.
		/// </summary>
		/// <param name="builder">The <see cref="IConfigurationBuilder"/> to add to.</param>
		/// <param name="config">configures the zookeeper optoin</param>
		public static IConfigurationBuilder AddZookeeper(this IConfigurationBuilder builder, Action<ZookeeperOption> config)
		{
			if (builder == null)
			{
				throw new ArgumentNullException(nameof(builder));
			}

			var option = ZookeeperOption.Default;
			config?.Invoke(option);

			var source = new ZookeeperConfigurationSource() { Option = option };
			builder.Add(source);

			return builder;
		}

		public static IConfigurationBuilder AddAllZookeeper(this IConfigurationBuilder builder, string nodeType, string instance)
		{
			var zookeeper = Environment.GetEnvironmentVariable("ESB_Zookeeper", EnvironmentVariableTarget.Machine);
			if (string.IsNullOrWhiteSpace(zookeeper))
				zookeeper = Environment.GetEnvironmentVariable("ESB_Zookeeper");


			var credentional = Environment.GetEnvironmentVariable("ESB_Zookeeper_Auth", EnvironmentVariableTarget.Machine);
			if (string.IsNullOrWhiteSpace(credentional))
				credentional = Environment.GetEnvironmentVariable("ESB_Zookeeper_Auth");

			var schema = Environment.GetEnvironmentVariable("ESB_Zookeeper_Schema", EnvironmentVariableTarget.Machine);
			if (string.IsNullOrWhiteSpace(credentional))
				schema = Environment.GetEnvironmentVariable("ESB_Zookeeper_Schema");

			var connectionTimeoutStr = Environment.GetEnvironmentVariable("ESB_Zookeeper_ConnectionTimeout", EnvironmentVariableTarget.Machine);
			if (string.IsNullOrWhiteSpace(connectionTimeoutStr))
				connectionTimeoutStr = Environment.GetEnvironmentVariable("ESB_Zookeeper_ConnectionTimeout");

			var sessionTimeoutStr = Environment.GetEnvironmentVariable("ESB_Zookeeper_SessionTimeout", EnvironmentVariableTarget.Machine);
			if (string.IsNullOrWhiteSpace(sessionTimeoutStr))
				sessionTimeoutStr = Environment.GetEnvironmentVariable("ESB_Zookeeper_SessionTimeout");

			//zookeeper = "10.100.8.184:2383";
			if (string.IsNullOrWhiteSpace(schema))
				schema = "digest";

			//credentional = "sasluser:245970";

			int.TryParse(connectionTimeoutStr, out int connectionTimeout);
			if (connectionTimeout == 0) connectionTimeout = 60_000;

			int.TryParse(sessionTimeoutStr, out int sessionTimeout);
			if (sessionTimeout == 0) sessionTimeout = 60_000;

			builder
				.AddZookeeper(option =>
				{
					option.ConnectionString = zookeeper;
					option.ConnectionTimeout = connectionTimeout;
					option.RootPath = $"/GlobalConfig";
					option.SessionTimeout = sessionTimeout;
					if (!string.IsNullOrWhiteSpace(credentional))
						option.AddAuthInfo(schema, System.Text.Encoding.UTF8.GetBytes(credentional));
				})
				.AddZookeeper(option =>
				 {
					 option.ConnectionString = zookeeper;
					 option.ConnectionTimeout = connectionTimeout;
					 option.RootPath = $"/{nodeType}/default";
					 option.SessionTimeout = sessionTimeout;
					 if (!string.IsNullOrWhiteSpace(credentional))
						 option.AddAuthInfo(schema, System.Text.Encoding.UTF8.GetBytes(credentional));
				 })
				.AddZookeeper(option =>
				{
					option.ConnectionString = zookeeper;
					option.ConnectionTimeout = connectionTimeout;
					option.RootPath = $"/{nodeType}/{GetIpAddress()}";
					option.SessionTimeout = sessionTimeout;
					if (!string.IsNullOrWhiteSpace(credentional))
						option.AddAuthInfo(schema, System.Text.Encoding.UTF8.GetBytes(credentional));
					option.SessionTimeout = sessionTimeout;
				})
				;

			if (!string.IsNullOrWhiteSpace(instance))
				builder.AddZookeeper(option =>
				{
					option.ConnectionString = zookeeper;
					option.ConnectionTimeout = connectionTimeout;
					option.RootPath = $"/{nodeType}/{GetIpAddress()}-{instance}";
					option.SessionTimeout = sessionTimeout;
					if (!string.IsNullOrWhiteSpace(credentional))
						option.AddAuthInfo(schema, System.Text.Encoding.UTF8.GetBytes(credentional));
				});

			return builder;
		}

		public static string GetInstanceName(this string[] args)
		{
			if (args.Length == 0) return null;
			var instance = args.FirstOrDefault(m => m.StartsWith("instance="));
			if (instance == null) return null;
			instance = instance.Replace("instance=", "");
			return instance;
		}

		public static void FlattenLeaves(IConfiguration config, string prefix, Dictionary<string, string> result)
		{
			//using:
			//var flattened = new Dictionary<string, string>();
			//ZookeeperConfigurationExtensions.FlattenLeaves(configuration, "", flattened);
			//File.WriteAllLines("config_flat.txt", flattened.Select(kv => $"{kv.Key}={kv.Value}"));


			foreach (var child in config.GetChildren())
			{
				var currentPath = string.IsNullOrEmpty(prefix) ? child.Key : $"{prefix}__{child.Key}";

				if (!child.GetChildren().Any())
				{
					result[currentPath] = EscapeValue(child.Value);
				}
				else
				{
					FlattenLeaves(child, currentPath, result);
				}
			}
		}

		static string EscapeValue(string value)
		{
			if (string.IsNullOrEmpty(value)) return "";
			return value.Replace("\r", "").Replace("\n", "\\n");
		}

		private static string GetIpAddress()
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
	}
}
