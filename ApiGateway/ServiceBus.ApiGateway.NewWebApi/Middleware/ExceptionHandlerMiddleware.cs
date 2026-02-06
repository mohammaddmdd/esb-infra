using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.RequestResponseIntercept.Enums;
using ServiceBus.ApiGateway.NewWebApi.Helper;
using ServiceBus.ApiGateway.NewWebApi.Interface;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.ExceptionHandler.Interface;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using System.Diagnostics;
using ServiceBus.ApiGateway.Core.Infra.Observability;

namespace ServiceBus.ApiGateway.NewWebApi.Middleware
{
	public class ExceptionHandlerMiddleware
	{
		private readonly EsbRequestDelegate _next;
		public ExceptionHandlerMiddleware(EsbRequestDelegate next)
		{
			_next = next;
		}

		public async Task InvokeAsync(RequestContext context, IExceptionHandlerFactory exceptionHandlerFactory)
		{
			using var activity = ObservabilityHelper.AddToTrace("ExceptionHandlerMiddleware", ActivityKind.Internal, tracePriority: ActivityPriority.Medium);
			try
			{
				//await _next.Invoke(context);
				await _next(context);
			}
			catch (Exception exception)
			{
				await exceptionHandlerFactory.HandleAndWriteResponse(context, exception, context.GetServiceBusVersion());
				activity.AddActivityException(exception);
			}
		}
	}
}
