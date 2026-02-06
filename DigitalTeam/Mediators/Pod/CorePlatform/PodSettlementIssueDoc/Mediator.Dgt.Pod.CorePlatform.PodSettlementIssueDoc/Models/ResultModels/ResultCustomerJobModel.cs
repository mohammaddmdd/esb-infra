using Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Models.ResultModels
{
    public class ResultCustomerJob
    {

        public string Code { get; set; }

        public string Name { get; set; }

        public string JobId { get; set; }

        public string JobDescription { get; set; }

        public static ResultCustomerJob Create(ResponseCustomerJob data)
        {
            if (data == null)
                return null;

            return new ResultCustomerJob()
            {
                Name = data.Name,
                Code = data.Code,
                JobDescription = data.JobDescription,
                JobId = data.JobId
            };
        }

    }
}
