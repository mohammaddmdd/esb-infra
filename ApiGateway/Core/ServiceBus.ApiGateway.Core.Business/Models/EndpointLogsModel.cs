using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class EndPointLogsModel
    {
        public int ModuleApiId { get; set; }
        public string RequestId { get; set; }
        public int ClientId { get; set; }
        public QueueExecutorZone RequestZone { get; set; }
        public QueueExecutorZone ExecutorZone { get; set; }
        public string RequestBody { get; set; }
        public string ResponseBody { get; set; }
        public int HttpStatusCode { get; set; }
        public DateTime ResponseDateTime { get; set; }
        public Guid StepId { get; set; }
        public int StepIndex { get; set; }
        public string ModuleSection { get; set; }
        public string OperationId { get; set; }
        public Guid? EndPointId { get; set; }
        public string EndPointUrl { get; set; }

        public static string Create(DispatcherMessage model)
        {
            var content = string.IsNullOrEmpty(model.X_Www_Form_Urlencoded_Content) ? model.SecondaryBodyBytes?.ConvertToString() : model.X_Www_Form_Urlencoded_Content;

            return new EndPointLogsModel
            {
                ClientId = model.ClientId,
                RequestId = model.RequestId,
                RequestZone = model.GetMediatorZone(),
                ExecutorZone = QueueExecutorZoneManager.Deserialize(SystemSettings.DispatcherOptions.CurrentZone),
                RequestBody = content?.ReadyToLog(model.GetMediatorRegexs()?.Where(w => w.LogPort == MediatorLogPort.HttpRequestBody).ToList(), model.ContentType),
                ResponseBody = model.EndPointResponse.ReadyToLog(model.GetMediatorRegexs()?.Where(w => w.LogPort == MediatorLogPort.HttpResponseBody).ToList(), model.ContentType),
                ResponseDateTime = DateTime.Now,
                HttpStatusCode = (int)model.StatusCode,
                ModuleApiId = model.RequestResponse.Module.RequestModuleApi.Id,
                StepIndex = model.MediatorIndex,
                StepId = model.RequestResponse.Module.RequestModuleApi.ModuleApiSteps[model.MediatorIndex].Id,
                ModuleSection = model.ModuleSection,
                EndPointUrl = model.RequestResponse.Module.RequestModuleApi.ModuleApiSteps[model.MediatorIndex].EndPoint.Url,
                EndPointId = model.RequestResponse.Module.RequestModuleApi.ModuleApiSteps[model.MediatorIndex].EndPoint.Id,
                OperationId = model.RequestResponse.Module.RequestModuleApi.OperationId
            }.ToJson();
        }
    }
}
