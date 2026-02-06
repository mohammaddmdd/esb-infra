using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public record MediatorModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string NameSpace { get; set; }
        public QueueExecutorZone Zone { get; set; }
        public int SkipProviderErrors { get; set; }
        public int Reversible { get; set; }
        public string EndPoint { get; set; }
        public List<MediatorRegexModel> MediatorRegexs { get; set; }
        public MediatorType MediatorType { get; set; }
        public string UsingVersion { get; set; }

        public static MediatorModel Set(Entities.Mediator model)
        {
            if (model == null)
                return null;
            return new MediatorModel
            {
                Id = model.Id,
                Name = model.Name,
                NameSpace = model.NameSpace,
                Zone = QueueExecutorZoneManager.Deserialize(model.Zone),
                SkipProviderErrors = model.SkipProviderErrors,
                Reversible = model.Reversible,
                EndPoint = model.RequestEndPoint?.Address?.Trim('/') + "/" + model.AttachPath?.Trim('/'),
                MediatorRegexs = model.MediatorRegexs.Select(MediatorRegexModel.Set).ToList(),
                MediatorType = model.MediatorType,
                UsingVersion = model.UsingVersion,
            };
        }
    }
}
