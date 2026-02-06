using System;

namespace Mediator.BusinessRule.WebService
{
    public class BusinessRuleOutputDto
    {
        public Guid Id { get; set; }
        public Guid BrId { get; set; }
        public string Items { get; set; }
        public bool IsBlackList { get; set; }
    }
}
