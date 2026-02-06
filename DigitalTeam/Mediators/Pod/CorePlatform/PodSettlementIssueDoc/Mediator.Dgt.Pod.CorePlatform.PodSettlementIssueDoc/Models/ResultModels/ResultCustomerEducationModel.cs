using Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Models.ResultModels
{
    public class ResultCustomerEducation
    {
        public string Name { get; set; }

        public string Code { get; set; }

        public long? EducationId { get; set; }

        public static ResultCustomerEducation Create(ResponseCustomerEducation data)
        {
            if (data == null)
                return null;

            return new ResultCustomerEducation()
            {
                Name = data.Name,
                Code = data.Code,
                EducationId = data.EducationId
            };
        }
    }
}
