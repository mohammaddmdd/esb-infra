using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Helpers;
using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResultModels
{
    public class ResultJob
    {
        public long? Id { get; set; }

        public string JobType { get; set; }

        public string Description { get; set; }

        public string CreationDate { get; set; }

        public bool? Deleted { get; set; }

        public static ResultJob Create(ResponseJob data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultJob()
            {
                CreationDate = data.CreationDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                Deleted = data.Deleted,
                JobType = data.JobType,
                Description = data.Description,
                Id = data.Id
            };
        }
    }
}