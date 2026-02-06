using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Bi.GetPersonnelInfo.Models
{
    public class RequestModel
    {
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1038")]
        public string NationalCode { get; set; }

        public string EmployeeName { get; set; }

        public string PersonnelCode { get; set; }

        public string WorkingStatusName { get; set; }

        public string JobName { get; set; }

        public string DepartmentCode { get; set; }

    }
}
