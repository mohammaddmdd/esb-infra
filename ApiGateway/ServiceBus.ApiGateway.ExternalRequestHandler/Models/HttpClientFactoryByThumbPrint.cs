using Apache.NMS;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Log;
using ServiceBus.ApiGateway.ExternalRequestHandler.Configs;
using ServiceBus.ApiGateway.ExternalRequestHandler.Interface;
using ServiceBus.ORMProvider.Interfaces;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.QueueProvider.Models;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;
using System.Threading;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Models
{
	public class HttpClientFactoryByThumbPrint : IHttpClientFactoryDefault
	{
		private readonly ConcurrentDictionary<string, Lazy<KeyValuePair<HttpClient, X509Certificate>>> _httpClients;
		private readonly RRMConfiguration _config;
		private static CookieContainer _cookieContainer = new CookieContainer();
		private readonly ILogger<IHttpClientFactoryDefault> _logger;
		private readonly bool ignoreCookie;
		private readonly IDataBaseEngineHandler _dataBaseEngineHandler;
		private readonly IActiveMqDynamicHandler _dynamicHandler;
		private readonly QueueConfiguration _queueOption;
		private readonly EncoderDecoderHandler _encoderDecoderHandler;

		public CookieContainer CookieContainer { get => _cookieContainer; set => _cookieContainer = value; }

		public HttpClientFactoryByThumbPrint(RRMConfiguration config,
			ILogger<HttpClientFactoryByThumbPrint> logger,
			IDataBaseEngineHandler dataBaseEngineHandler,
			IActiveMqDynamicHandler dynamicHandler,
			QueueConfiguration queueOption,
			EncoderDecoderHandler encoderDecoderHandler,
			bool ignoreCookie = false)
		{
			ServicePointManager.DnsRefreshTimeout = config.DnsRefreshTimeout;
			ServicePointManager.DefaultConnectionLimit = config.DefaultConnectionLimit;
			ServicePointManager.MaxServicePointIdleTime = config.ConnectionIdleTime;
			ServicePointManager.ReusePort = true;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;

			_httpClients = new ConcurrentDictionary<string, Lazy<KeyValuePair<HttpClient, X509Certificate>>>();
			_config = config;
			_logger = logger;
			this.ignoreCookie = ignoreCookie;
			_dataBaseEngineHandler = dataBaseEngineHandler;
			_dynamicHandler = dynamicHandler;
			_queueOption = queueOption;
			_encoderDecoderHandler = encoderDecoderHandler;
		}

		public KeyValuePair<HttpClient, X509Certificate> GetOrCreate(CertificateByThumbPrintModel certificateByThumbPrintModel)
		{
			try
			{
				var clientResult = _httpClients.GetOrAdd($"{certificateByThumbPrintModel.Thumbprint}{certificateByThumbPrintModel.ExtraKey}",
							 uri => new Lazy<KeyValuePair<HttpClient, X509Certificate>>(() =>
							 {
								 X509Certificate certificate = null;
								 var socketHandler = new SocketsHttpHandler
								 {
									 MaxConnectionsPerServer = _config.MaxConnectionPerUri,
									 PooledConnectionIdleTimeout = TimeSpan.FromMilliseconds(_config.ConnectionIdleTime),
									 PooledConnectionLifetime = TimeSpan.FromMilliseconds(_config.ConnectionLeaseTimeout),
									 CookieContainer = _cookieContainer,
									 SslOptions =
									 {
										 RemoteCertificateValidationCallback = (sender, cert, chain, errors) => true
									 }
								 };

								 if (ignoreCookie)
								 {
									 socketHandler.CookieContainer = null;
									 socketHandler.UseCookies = false;
								 }

								 if (_config.AutomaticDecompression)
									 socketHandler.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;

								 if (certificateByThumbPrintModel.IncludeClientCert)
								 {
									 certificate = GetCertificateByThumbPrint(certificateByThumbPrintModel);
									 socketHandler.SslOptions.ClientCertificates = new X509CertificateCollection
									 {
										 certificate
									 };
								 }

								 var client = new HttpClient(socketHandler, disposeHandler: false);

								 SetConnectionConfiguration(client, _config);

								 return new KeyValuePair<HttpClient, X509Certificate>(client, certificate);
							 },

							 LazyThreadSafetyMode.ExecutionAndPublication)).Value;
				return clientResult;
			}
			catch (Exception ex)
			{
				_httpClients
					.TryRemove($"{certificateByThumbPrintModel.Thumbprint}{certificateByThumbPrintModel.ExtraKey}", out Lazy<KeyValuePair<HttpClient, X509Certificate>> s);

				throw;
			}

		}

		public void Dispose()
		{
			foreach (var httpClient in _httpClients.Values)
			{
				httpClient.Value.Key.Dispose();
			}
		}

		private static void SetConnectionConfiguration(HttpClient client, RRMConfiguration config)
		{
			client.DefaultRequestHeaders.ConnectionClose = false;
			SetRequestTimeout(TimeSpan.FromMilliseconds(config.HttpClientTimeOut), client);
		}

		private static void SetRequestTimeout(TimeSpan? timeout, HttpClient client)
		{
			if (timeout.HasValue)
			{
				client.Timeout = timeout.Value;
			}
		}

		private X509Certificate GetCertificateByThumbPrint(CertificateByThumbPrintModel model)
		{
			try
			{
				if (_config.LoadCertificateFromDB)
				{
					_logger.LogInformation("Get SSL ThumbPrint From DB");

					X509Certificate x509Certificate = null;
					string responseBody = string.Empty;
					string certificatePassword = string.Empty;

					var query = DbRequestModel
					.GetRequestEndpointCertificate(
						requestId: model.RequestId,
						connectionName: "ESBDB",
						timeOut: 120,
						maxRetryCount: 2,
						paramList: null,
						dbKind: _config.DbType,
						commandOperator: DbCommandOperator.QueryAsync,
						useSingletonConnection: true);

					if (_config.DbType.ToLower() == "oracle")
						query.Parameters = new Dictionary<string, object>() { { "id", model.EndpointId.ToUpper() } };
					else if (_config.DbType.ToLower() == "sql")
						query.Parameters = new Dictionary<string, object>() { { "@id", model.EndpointId } };

					if (model.Zone.ToLower() == _config.CurrentZone.ToLower())
					{
						var response = _dataBaseEngineHandler.ComputeAsync(query).GetAwaiter().GetResult();
						responseBody = response.Body;
					}
					else
					{
						var queue = new QueueResponse();

						var message = new QueueMessage
						{
							CoRelationId = model.RequestId,
							CreateDateTime = DateTime.Now,
							DataKind = (int)ProxyReqKind.DbRequest,
							DataKindName = ProxyReqKind.DbRequest.ToString(),
							MessageBody = query.ToSafeJson(),
							MsgPriority = MsgPriority.VeryHigh,
							QueueName = model.Zone.AppendAppVersion(),
							TimeOut = model.RequestTimeout,
							TimeToLive = model.RequestTimeout,
							RequestId = model.RequestId,
							Properties = new List<ActiveMqProperty>()
							{
								new ActiveMqProperty(){Name= "WaitForResponse", Value= true , Type = ActiveMqPropertyType.Bool},
								new ActiveMqProperty(){Name= "DataKind", Value=  ProxyReqKind.DbRequest.ToString() , Type = ActiveMqPropertyType.String},
								new ActiveMqProperty(){Name= "RequestId", Value= model.RequestId , Type = ActiveMqPropertyType.String},
							}
						};

						if (_queueOption.SendAckBeforeProcess != null)
							message.Properties.Add(new ActiveMqProperty() { Name = "SendAckBefore", Value = _queueOption.SendAckBeforeProcess, Type = ActiveMqPropertyType.Bool });

						queue = _dynamicHandler.SendSync(message, LogState.Trace).GetAwaiter().GetResult();
						responseBody = queue.Response.JsonDeserialize<QueueResponseThumbPrintModel>().Body;
					}

					var requestEndpoints = JsonConvert.DeserializeObject<List<RequestEndpointThumbPrintModel>>(responseBody);

					if (requestEndpoints[0].Certificate != null)
					{
						if (!string.IsNullOrEmpty(requestEndpoints[0]?.CertificatePassword))
							certificatePassword = _encoderDecoderHandler.DecodeRaw(requestEndpoints[0]?.CertificatePassword, Constants.CertificateKey);

						x509Certificate = new X509Certificate(requestEndpoints[0].Certificate, certificatePassword);
						if (x509Certificate != null)
							return x509Certificate;
					}

					_logger.LogWarning("SSLThumbPrintNotFound From DB");

					return GetCertificateFromWindows(model);
				}
				else
					return GetCertificateFromWindows(model);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, ex.Message);
				throw new Exception($"SSLThumbPrintNotFound");
			}
		}

		private X509Certificate GetCertificateFromWindows(CertificateByThumbPrintModel model)
		{
			_logger.LogInformation("Get SSL ThumbPrint From Windows");

			X509CertificateCollection collection;

			using (var certCollectionLocalMachine = new X509Store(StoreName.My, StoreLocation.LocalMachine))
			{
				certCollectionLocalMachine.Open(OpenFlags.ReadOnly);
				collection = certCollectionLocalMachine.Certificates.Find(X509FindType.FindByThumbprint, model.Thumbprint, false);
				if (collection.Count == 0)
				{
					using (var certCollectionCurrentUser = new X509Store(StoreName.My, StoreLocation.CurrentUser))
					{
						certCollectionCurrentUser.Open(OpenFlags.ReadOnly);
						collection = certCollectionCurrentUser.Certificates.Find(X509FindType.FindByThumbprint, model.Thumbprint, false);
						certCollectionCurrentUser.Close();
					}
				}
				certCollectionLocalMachine.Close();
			}

			if (collection.Count > 0)
				return collection[0];

			throw new Exception($@"RId : {model.RequestId} -- SSL ThumbPrint NotFound {model.Thumbprint}");
		}
	}

	public class HttpClientFactoryByThumbPrintWithoutCookie : HttpClientFactoryByThumbPrint
	{
		public HttpClientFactoryByThumbPrintWithoutCookie(RRMConfiguration config, ILogger<HttpClientFactoryByThumbPrint> logger, IDataBaseEngineHandler dataBaseEngineHandler, IActiveMqDynamicHandler dynamicHandler, QueueConfiguration queueOption, EncoderDecoderHandler encoderDecoderHandler) : base(config, logger, dataBaseEngineHandler, dynamicHandler, queueOption, encoderDecoderHandler, true)
		{
		}
	}
}
