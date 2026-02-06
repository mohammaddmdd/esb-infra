using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class Bank 
    {
        public Bank()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();

            ModuleApiInputTypes = new List<ModuleApiInputOutputType>();
        }
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Title { get; set; }

        public virtual List<ModuleApiInputOutputType> ModuleApiInputTypes { get; set; }
    }
}
