using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class ScopeModuleApi 
    {
        public ScopeModuleApi()
        {
        }
        public int Id { get; set; }
        public int ScopeId { get; set; }
        public int ModuleApiId { get; set; }

        public Scope Scope { get; set; }
        public ModuleApi ModuleApi { get; set; }
    }
}