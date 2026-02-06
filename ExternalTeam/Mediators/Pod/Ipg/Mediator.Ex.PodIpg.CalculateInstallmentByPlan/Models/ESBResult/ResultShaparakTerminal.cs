using Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Helpers;
using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.ESBResult
{
    public class ResultShaparakTerminal
    {
        public long? Id { get; set; }
        public long? TerminalNumber { get; set; }
        [JsonConverter(typeof(LongToDateConverter))]
        public long? CreationDate { get; set; }
        public string Name { get; set; }
    }
}
