using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Threading;
using ServiceBus.ApiGateway.Core.Infra.Authentication;
using Newtonsoft.Json;
using Microsoft.Extensions.DependencyInjection;
using SharedLibrary_Temp;
using ServiceBus.ApiGateway.Core.Infra.GlobalModel;

namespace ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete
{
	public class RequestContext : IDisposable
	{
		private bool disposedValue;

		public RequestContext() { }
		public RequestContext(IHeaderDictionary requestHeaders, IHeaderDictionary responseHeaders, RequestConnectionInfo connectionInfo, IServiceProvider serviceProvider)
		{
			Request = new IncomingRequest(requestHeaders, true);
			Connection = connectionInfo;
			Response = new Response(responseHeaders);
			User = new ClaimPrincipal();
			RequestServices = serviceProvider;
			Scope = RequestServices?.CreateScope();
		}

		public RequestContext(IHeaderDictionary requestHeaders, IHeaderDictionary responseHeaders, RequestConnectionInfo connectionInfo, bool contextBuildFromQueuePath)
		{
			Request = new IncomingRequest(requestHeaders, true);
			Connection = connectionInfo;
			Response = new Response(responseHeaders);
			User = new ClaimPrincipal();
			ContextBuildFromQueuePath = contextBuildFromQueuePath;
		}

		public RequestContext(IHeaderDictionary requestHeaders, IHeaderDictionary responseHeaders, RequestConnectionInfo connectionInfo, object serviceProvider, object scope)
		{
			Request = new IncomingRequest(requestHeaders, true);
			Connection = connectionInfo;
			Response = new Response(responseHeaders);
			User = new ClaimPrincipal();
			RequestServices = (IServiceProvider)serviceProvider;
			Scope = (IServiceScope)scope;
		}

		public RequestContext(IHeaderDictionary requestHeaders, IHeaderDictionary responseHeaders, ConnectionInfo connectionInfo, IServiceProvider serviceProvider, IServiceScope scope)
		{
			Request = new IncomingRequest(requestHeaders, true);
			Connection = connectionInfo;
			Response = new Response(responseHeaders);
			User = new ClaimPrincipal();
			RequestServices = serviceProvider;
			Scope = scope;
		}

		public RequestContext DeepCopy(object requestRes, IServiceScope scope, int index)
		{
			string userClaim = UserClaim;
			try
			{
				if (!string.IsNullOrWhiteSpace(UserClaim) && UserClaim.Trim().StartsWith('['))
					userClaim = UserClaim.JsonDeserialize<List<object>>()[index].ToJson();
			}
			catch
			{
			}

			return new RequestContext(Request.Headers, Response.Headers, Connection, RequestServices, scope)
			{
				RequestResponse = requestRes,
				User = User,
				UserClaim = userClaim,
			};
		}

		public BatchRequestModel BatchRequestModel { get; set; }
		public object RequestResponse { get; set; }
		public IServiceProvider RequestServices { get; set; }
		public IServiceScope Scope { get; set; }
		public bool ContextBuildFromQueuePath { get; set; } = false;

		public IncomingRequest Request { get; }
		public Response Response { get; }
		public ConnectionInfo Connection { get; }
		public ClaimPrincipal User { get; set; }
		public IDictionary<object, object> Items { get; set; }
		public CancellationToken RequestAborted { get; set; }
		public string TraceIdentifier { get; set; }
		public string UserClaim { get; set; }
		public bool IsServiceLevelTransaction { get; set; } = false;
		public bool IsServiceLevelTransactionReverse { get; set; } = false;
		public List<IMediatorTransaction> ServiceLevelTransactions { get; set; } = new();


		public void Abort()
		{

		}

		internal Endpoint GetEndpoint()
		{
			if (this == null)
			{
				throw new ArgumentNullException(nameof(this.Request));
			}

			return new Endpoint();
		}

		protected virtual void Dispose(bool disposing)
		{
			if (!disposedValue)
			{
				if (disposing)
				{
					User = null;
					Items = null;
					RequestServices = null;
					RequestResponse = null;
					Request.Body = null;
					BatchRequestModel = null;
					Request.Dispose();
				}
				disposedValue = true;
			}
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}
	}
}
