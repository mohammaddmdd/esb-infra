using System;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace ServiceBus.ApiGateway.Core.Business.Models
{

    public record BaseRedisInputModel
    {
        public DateTime? InsertDate { get; set; } = null;
    }
    public record ModuleModel : BaseRedisInputModel
    {
        public int Id { get; set; }
        public bool IsActive { get; set; }
        public ModuleType ModuleType { get; set; }
        public string SoapTargetNamespace { get; set; }
        public string ModuleSection { get; set; }
        public string Name { get; set; }
        public string AuthenticationSchema { get; set; }
        public bool BufferBigSizeReq { get; set; }

        public List<TransformHeaderModel> TransformHeaders { get; set; } = new List<TransformHeaderModel>();
        public List<StaticHeaderModel> StaticHeaders { get; set; } = new List<StaticHeaderModel>();
        public List<SystemHeaderModel> SystemHeaders { get; set; } = new List<SystemHeaderModel>();
        public List<ModuleEndPointModel> ModuleEndPoints { get; set; } = new List<ModuleEndPointModel>();
        public List<ModuleApiModel> ModuleApis { get; set; } = new List<ModuleApiModel>();
        public ModuleApiModel RequestModuleApi { get; set; }
        public ESBConnectionType ESBConnectionType { get; set; }
        public List<StaticValueModel> StaticValues { get; set; } = new List<StaticValueModel>();
        public List<TotalHeadersModel> TotalHeaderKeys => TransformHeaders
           .Select(a => new TotalHeadersModel() { Name = a.OutgoingName ?? a.IncomingName, Type = a.HeaderType })
           .Union(SystemHeaders.Select(a => new TotalHeadersModel() { Name = a.OutgoingName, Type = HeaderType.Input }))
           .Union(StaticHeaders.Select(a => new TotalHeadersModel() { Name = a.OutgoingName, Type = HeaderType.Input }))
            .ToList();

        public static ModuleModel Set(Module model)
        {
            if (model == null)
                return null;

            var result = new ModuleModel
            {
                Id = model.Id,
                IsActive = model.IsActive,
                ModuleType = model.ModuleType,
                SoapTargetNamespace = model.SoapTargetNamespace,
                ModuleSection = model.ModuleSection,
                Name = model.Name,
                AuthenticationSchema = model.AuthenticationSchema,
                ESBConnectionType = model.ESBConnectionType,
                BufferBigSizeReq = model.BufferBigSizeReq
            };

            result.ModuleEndPoints = model.ModuleEndPoints?.Select(endpoint => new ModuleEndPointModel
            {
                Id = endpoint.Id,
                Url = endpoint.Url
            }).ToList();

            result.StaticValues = model.StaticValues.Select(StaticValueModel.Set).ToList();
            result.ModuleApis = model.ModuleApis?.Select(ModuleApiModel.Set).ToList();//.Where(w => w.IsActive)


            var moduleHeaders = model.Headers.Where(s => s.IsActive).ToList();
            if (moduleHeaders != null && moduleHeaders.Any())
            {
                result.TransformHeaders = moduleHeaders.OfType<TransformHeader>()?.Select(TransformHeaderModel.Set).ToList();
                result.StaticHeaders = moduleHeaders.OfType<StaticHeader>()?.Select(StaticHeaderModel.Set).ToList();
                result.SystemHeaders = moduleHeaders.OfType<SystemHeader>()?.Select(SystemHeaderModel.Set).ToList();
            }

            if (!string.IsNullOrEmpty(SystemSettings.RequestManagerOptions.StaticTransformInputHeaders))
            {
                var transformInputHeaders = SystemSettings.RequestManagerOptions.StaticTransformInputHeaders.SplitString(",");

                result.TransformHeaders.AddRange(transformInputHeaders
                    .Where(a => result.TransformHeaders.All(b => !string.Equals(b.OutgoingName, a, StringComparison.CurrentCultureIgnoreCase)))
                    .Select(header => TransformHeaderModel.SetInput(header, HeaderType.Input)));
            }

            return result;
        }
    }
}