using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class RequestEndPoint
    {
        public RequestEndPoint()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();

            Mediators = new List<Mediator>();
            ModuleApiSteps = new List<ModuleApiStep>();
        }
        [Key]
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public CommunicationType CommunicationType { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public List<Mediator> Mediators { get; set; }
        public List<ModuleApiStep> ModuleApiSteps { get; set; }
        public string ThumbPrint { get; set; }
        public bool IncludeCertificate { get; set; }
        public byte[] Certificate { get; set; }
        public string CertificatePassword { get; set; }
        public string QueueUsername { get; set; }
        public string QueuePassword { get; set; }
        public DateTime? UpdateAt { get; set; }
    }
}
