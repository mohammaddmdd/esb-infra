using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class ModuleApiProp : Entity
    {
        public ModuleApiProp()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string DefaultValue { get; set; }
        public string Description { get; set; }
        public ModuleApi ModuleApi { get; set; }
    }

}
