using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipelines;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete
{
	public class IncomingRequest
	{
		public IncomingRequest(IHeaderDictionary headers, bool hasFormContentType)
		{
			Headers = headers;
			HasFormContentType = hasFormContentType;
		}
		public IncomingRequest() { }
		public void Import(HttpRequest req)
		{
			Path = req.Path;
			PathBase = req.PathBase;
			Method = req.Method;
			ContentType = req.ContentType;
			Scheme = req.Scheme;
			Host = req.Host;
			IsHttps = req.IsHttps;
			Protocol = req.Protocol;
			QueryString = req.QueryString;
			HasFormContentType = req.HasFormContentType;
			Headers = req.Headers;
			BodyStream = req.Body;
		}

		public string Method { get; set; }
		public string Scheme { get; set; }
		public bool IsHttps { get; set; }
		public HostString Host { get; set; }
		public PathString PathBase { get; set; }
		public PathString Path { get; set; }
		public QueryString QueryString { get; set; }
		public IQueryCollection Query { get; set; }
		public string Protocol { get; set; }
		public IHeaderDictionary Headers { get; set; }
		// public IRequestCookieCollection Cookies { get; set; }
		// public long? ContentLength { get; set; }
		public string ContentType { get; set; }
		public Stream BodyStream { get; set; }
		public byte[] Body { get; set; }
		public bool BigRequest { get; set; } = false;

		public List<string> LargeFilePaths { get; set; }

		private string _bodyContent;
		public string BodyContent
		{
			get
			{
				if (_bodyContent is null)
					_bodyContent = System.Text.Encoding.UTF8.GetString(Body);

				return _bodyContent;
			}
			set
			{
				_bodyContent = value;
			}
		}
		//  public virtual PipeReader BodyReader { get => throw new NotImplementedException(); }
		public bool HasFormContentType { get; set; }
		//  public IFormCollection Form { get; set; }

		//public Task<IFormCollection> ReadFormAsync(CancellationToken cancellationToken = new CancellationToken())
		//{
		//    return null;
		//}

		// public virtual RouteValueDictionary RouteValues { get; set; }

		public void Dispose()
		{
			BodyContent = null;
			Body = null;
			BodyStream = null;
		}
	}
}