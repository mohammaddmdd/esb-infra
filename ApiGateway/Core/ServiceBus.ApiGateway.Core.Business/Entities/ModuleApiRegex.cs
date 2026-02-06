using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class ModuleApiRegex : Entity
    {
        public ModuleApiRegex()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }
        //[Required]
        public ModuleApi ModuleApi { get; set; }
        //[Required]
        public RegexRoll RegexRoll { get; set; }
        //[Required]
        public ModuleApiLogPort LogPort { get; set; }
        public string RegexInput { get; set; }
        public string ReplacePattern { get; set; }
        public bool IsActive { get; set; }
    }
}
