using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    [Serializable]
    public record TransformHeaderModel : HeaderModel
    {
        public string IncomingName { get; set; }
        public HeaderType HeaderType { get; set; }

        public static TransformHeaderModel Set(TransformHeader transformHeader)
        {
            return new TransformHeaderModel
            {
                OutgoingName = transformHeader.OutgoingName ?? transformHeader.IncomingName,
                IncomingName = transformHeader.IncomingName,
                HeaderType = transformHeader.HeaderType,
                ModuleApiId = transformHeader.ModuleApiId,
                ModuleId = transformHeader.ModuleId,
                ModuleApiStepId = transformHeader.ModuleApiStepId
            };
        }

        public static TransformHeaderModel SetInput(string header, HeaderType headerType, int? moduleApiId = null)
        {
            return new TransformHeaderModel
            {
                OutgoingName = header,
                IncomingName = header,
                HeaderType = headerType,
                ModuleApiId = moduleApiId ?? null
            };
        }
    }
}