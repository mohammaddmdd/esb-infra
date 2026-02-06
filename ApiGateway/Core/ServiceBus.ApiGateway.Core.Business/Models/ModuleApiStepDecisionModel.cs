using ServiceBus.ApiGateway.Core.Business.Entities;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public record ModuleApiStepDecisionModel
    {
        public Guid Id { get; set; }
        public int Index { get; set; }
        public string Kind { get; set; }
        public string Parameter { get; set; }
        public string ParamType { get; set; }
        public string Condition { get; set; }
        public string Value { get; set; }
        public int GotoIndex { get; set; }
        public string Response { get; set; }
        public HttpStatusCode HttpStatusCode { get; set; } = HttpStatusCode.OK;
        public string ContentType { get; set; }
        public bool MergeContent { get; set; }

        public static ModuleApiStepDecisionModel Set(ModuleApiStepDecision model)
        {
            if (model == null) return null;

            return new ModuleApiStepDecisionModel
            {
                Id = model.Id,
                Index = model.Index,
                Kind = model.Kind,
                Parameter = model.Parameter,
                ParamType = model.ParamType,
                Condition = model.Condition,
                Value = model.Value,
                GotoIndex = model.GotoIndex ?? 0,
                Response = model.Response,
                ContentType = model.ContentType,
                HttpStatusCode = model.HttpStatusCode,
                MergeContent = model.MergeContent
            };
        }
    }
}
