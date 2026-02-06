using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class MediatorRegex : Entity
    {
        public MediatorRegex()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();
        }

        public Guid Id { get; set; }
        [Required]
        public Mediator Mediator { get; set; }
        [Required]
        public RegexRoll RegexRoll { get; set; }
        [Required]
        public MediatorLogPort LogPort { get; set; }
        public string RegexInput { get; set; }
        public string ReplacePattern { get; set; }
        public bool IsActive { get; set; }
    }
}
