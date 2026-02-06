using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class Mediator : Entity
    {
        public Mediator()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();
            MediatorRegexs = new List<MediatorRegex>();
            ModuleApiSteps = new List<ModuleApiStep>();
            BusinessRuleTemplateMediators = new List<BusinessRuleTemplateMediator>();
        }

        [Key]
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string NameSpace { get; set; }
        public string Zone { get; set; }
        //public ExecutorZone ExecutorZone { get; set; }
        public int SkipProviderErrors { get; set; } = 0;
        public int Reversible { get; set; } = 0;
        public RequestEndPoint RequestEndPoint { get; set; }
        public string AttachPath { get; set; }
        public int RequestTimeout { get; set; }
        public Nullable<DateTime> ModifyDate { get; set; }
        public MediatorType MediatorType { get; set; } = MediatorType.Service;
        public string UsingVersion { get; set; }
        public List<ModuleApiStep> ModuleApiSteps { get; set; }
        public List<MediatorRegex> MediatorRegexs { get; set; }
        public List<BusinessRuleTemplateMediator> BusinessRuleTemplateMediators { get; set; }
    }
}
