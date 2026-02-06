using Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Helpers;
using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Models.ResultModels
{
    public class ResultCmsTerminalSrv
    {        
        public long? Id { get; set; }
        
        public string Name { get; set; }
        
        public long? TerminalNumber { get; set; }

        [JsonConverter(typeof(LongToDateConverter))]
        public long? CreationDate { get; set; }
    }
}
