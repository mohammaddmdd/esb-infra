
using System.Collections.Generic;

namespace Mediator.In.CCA.ScoringApiServices.Models
{
    public class ResponseModel
    {
        public List<ValidApiservice> ValidApiServices { get; set; }
        public List<InprogressApiServices> InprogressApiServices { get; set; }
        public List<InCallingListApiServices> InCallingListApiServices { get; set; }
        public List<OtherApiServices> OtherApiServices { get; set; }
    }
    public class ValidApiservice
    {
        public string ApiServiceBusinessId { get; set; }
        public string ApiServiceTitle { get; set; }
        public string ExpireTime { get; set; }
    }

    public class InprogressApiServices
    {
        public string ApiServiceBusinessId { get; set; }
        public string ApiServiceTitle { get; set; }
    }

    public class InCallingListApiServices
    {
        public string ApiServiceBusinessId { get; set; }
        public string ApiServiceTitle { get; set; }
    }

    public class OtherApiServices
    {
        public string ApiServiceBusinessId { get; set; }
        public string ApiServiceTitle { get; set; }
    }

}
