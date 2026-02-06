using System;


namespace ServiceBus.Dashboard.Api.SharedModel.Feature.RegexRolls.Models
{
    public class RegexRollDTO
    {
        public Guid Guid { get; set; }
        public string Name { get; set; }
        public string Pattern { get; set; }
        public string Description { get; set; }
    }
}