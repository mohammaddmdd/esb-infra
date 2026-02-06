using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class ModuleApiInputOutputType: Entity
    {

        public ModuleApiInputOutputType()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();
        }
        
        [Key]
        public Guid Id { get; set; }
        [ForeignKey("ModuleApi")]
        public int ModuleApiId { get; set; }
        [ForeignKey("Bank")]
        public Guid BankId { get; set; }
        public string Cs { get; set; }
        public byte[] Dll { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public bool IsOutput { get; set; }
        public Bank Bank { get; set; }
        public ModuleApi ModuleApi { get; set; }
    }
}
