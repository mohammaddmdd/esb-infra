using Newtonsoft.Json;
namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.EndPointResponse
{
    public class ResponseLoanSrv
    {
        [JsonProperty("id")]
        public long? Id { get; set; }
        [JsonProperty("subjectInvoice")]
        public CommissionInvoice SubjectInvoice { get; set; }
        [JsonProperty("grantor")]
        public ResponseGrantor Grantor { get; set; }
        [JsonProperty("Contract")]
        public ResponseContract Contract { get; set; }
    }
}
