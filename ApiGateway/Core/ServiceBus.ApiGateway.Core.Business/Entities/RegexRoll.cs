using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class RegexRoll : Entity
    {
        public RegexRoll()
        {
            MediatorRegexs = new List<MediatorRegex>();
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();
        }

        [Key]
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Pattern { get; set; }
        public string Description { get; set; }
        public List<MediatorRegex> MediatorRegexs { get; set; }
        public List<ModuleApiRegex> ModuleApiRegexes { get; set; }
    }
}
