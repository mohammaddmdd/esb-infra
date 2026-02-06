using Mediator.Ex.PodIpg.GetInvoiceListBrief.Helpers;
using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.GetInvoiceListBrief.Models.ResponseModels
{
    public class CmsTerminalSrv
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public long? TerminalNumber { get; set; }


        [JsonConverter(typeof(LongToDateConverter))]
        public long? CreationDate { get; set; }
    }
}
