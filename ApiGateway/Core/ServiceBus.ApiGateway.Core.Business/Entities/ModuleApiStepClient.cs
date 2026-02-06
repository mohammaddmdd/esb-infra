using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class ModuleApiStepClient : Entity
    {
        public ModuleApiStepClient()
        {
        }
        public Guid ModuleApiStepId { get; set; }
        public int ClientId { get; set; }

        //public ModuleApiStep ModuleApiStep { get; set; }
        public Client Client { get; set; }
    }
}
