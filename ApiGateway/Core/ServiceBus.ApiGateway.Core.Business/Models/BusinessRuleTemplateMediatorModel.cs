using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public record BusinessRuleTemplateMediatorModel
    {
        public string NameSpace { get; set; }
        public QueueExecutorZone Zone { get; set; }
        public int SkipProviderErrors { get; set; }
        public int Reversible { get; set; }
        public RequestEndPointModel EndPoint { get; set; }
        public int Step { get; set; }
        public List<MediatorRegexSmallModel> MediatorRegexs { get; set; }
        public TimeSpan RequestTimeout { get; set; }

        public static BusinessRuleTemplateMediatorModel Set(BusinessRuleTemplateMediator dbModel)
        {
            if (dbModel?.Mediator == null)
                return null;

            return new BusinessRuleTemplateMediatorModel
            {
                NameSpace = dbModel.Mediator.NameSpace,
                Zone = QueueExecutorZoneManager.Deserialize(dbModel.Mediator.Zone),
                EndPoint = RequestEndPointModel.Set(dbModel.Mediator.RequestEndPoint),
                Step = dbModel.Step,
                MediatorRegexs = dbModel.Mediator.MediatorRegexs.Select(MediatorRegexSmallModel.Set).ToList(),
                RequestTimeout = TimeSpan.FromMilliseconds(dbModel.Mediator.RequestTimeout == 0 ? SystemSettings.DispatcherOptions.RequestTimeout : dbModel.Mediator.RequestTimeout)
            };
        }
    }
}
