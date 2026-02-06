using Serilog.Core;
using Serilog.Events;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;

namespace ServiceBus.ApiGateway.Core.Business.LogExtensions
{
    //public class InProcessRequestIdEnricher : ILogEventEnricher
    //{
    //    private readonly RequestContext _requestContext;
    //    private readonly bool isAsync;
    //    private readonly HttpRequestCallType httpRequestCallType;

    //    public InProcessRequestIdEnricher(RequestContext requestContext, bool isAsync, HttpRequestCallType httpRequestCallType)
    //    {
    //       this._requestContext = requestContext;
    //        this.isAsync = isAsync;
    //        this.httpRequestCallType = httpRequestCallType;
    //    }
    //    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    //    {
    //        var propReqId = propertyFactory.CreateProperty(Core.Business.Constants.RequestId, _requestContext.Request.Headers["RequestGUID"].ToSafeString()+ $"_{(isAsync ? "Async_" : "Sync_")}{httpRequestCallType.ToSafeString()}");
    //        logEvent.AddOrUpdateProperty(propReqId);

    //        //var propCallType = propertyFactory.CreateProperty(Core.Business.Constants.CallType, $"_{(isAsync ? "Async_" : "Sync_")}{httpRequestCallType.ToSafeString()}");
    //        //logEvent.AddOrUpdateProperty(propCallType);
    //    }
    //}
}
