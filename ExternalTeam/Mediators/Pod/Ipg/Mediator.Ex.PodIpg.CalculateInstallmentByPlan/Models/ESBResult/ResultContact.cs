using Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Helpers;
using Newtonsoft.Json;
using System.Collections.Generic;
namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.ESBResult
{
    public class ResultContact
    {
        public long? Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public long? OwnerId { get; set; }
        public string CreationDate { get; set; }
        public long? UserId { get; set; }
        public string Access { get; set; }
        public bool? Cancelable { get; set; }
        public List<string> Scopes { get; set; }
    }
}
