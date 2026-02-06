using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using System.Diagnostics;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Implementation;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Infra.Log;

namespace ServiceBus.ApiGateway.Business.Helper
{
    public class GroupPipelineHandler
    {
        private readonly ILogger<GroupPipelineHandler> _logger;
        private EsbRequestDelegate requestDelegate;

        public GroupPipelineHandler(
            ILogger<GroupPipelineHandler> logger,
            GroupPipelineAppBuilder groupCallAppBuilder)
        {
            _logger = logger;
            requestDelegate = groupCallAppBuilder.RequestDelegate;
        }

        //public async Task Call(RequestContext requestContext)
        //{
        //    var requestResponse = RequestResponseModel.Set(dispatcherMessage, currentStep, HttpRequestCallType.SelfCall);
        //    if (currentStep.StepRunningKind == StepRunningKind.Sync)
        //        return await CallSync(requestResponse, currentStep);

        //    return await CallAsync(requestResponse, currentStep);
        //}

        public async Task CallSync(RequestContext requestContext , LogState? logState)
        {
            _logger.LogWithState($"Try to Exec GroupPipeline" , logState);

            Stopwatch stopwatch = Stopwatch.StartNew();

            stopwatch.Start();
            await requestDelegate.Invoke(requestContext);
            stopwatch.Stop();

            _logger.LogWithState($"GroupPipeline finished. dTime: {stopwatch.ElapsedMilliseconds}", logState);
        }

        private Task CallAsync(RequestContext requestContext)
        {
            var requestResponse = (RequestResponseModel)requestContext.RequestResponse;

            return Task.Run(() => CallSync(requestContext , requestResponse?.Module?.RequestModuleApi?.LogState));
        }

    }
}