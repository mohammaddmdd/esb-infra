using Mediator.Dgt.Pod.PodSpace.SearchDocument.Helpers;
using Mediator.Dgt.Pod.PodSpace.SearchDocument.Models.ResponseModels;
using Mediator.Dgt.Pod.PodSpace.SearchDocument.Shared;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.PodSpace.SearchDocument.Models.ResultModels
{
    public class ResultList
    {
        public string FormType { get; set; }

        public string FileHash { get; set; }

        public List<string> Attachments { get; set; }

        public ResultUploader Uploader { get; set; }

        public string Status { get; set; }

        public string Created { get; set; }

        public string Updated { get; set; }

        public string Name { get; set; }

        public long? BranchId { get; set; }

        public string TrackId { get; set; }

        public ResultDetails Details { get; set; }

        public List<ResultPapers> Papers { get; set; }

        public static ResultList Create(ResponseList data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultList
            {
                Status = data.Status,
                Attachments = data.Attachments,
                BranchId = data.BranchId,
                Details = ResultDetails.Create(data.Details),
                FileHash = data.FileHash,
                FormType = data.FormType,
                Name = data.Name,
                Updated = data.Updated.ConvertMilliSecondToDateTimeString(logger, ConstVariables.DateTimeFormatInMilliSeconds),
                Created = data.Created.ConvertMilliSecondToDateTimeString(logger, ConstVariables.DateTimeFormatInMilliSeconds),
                Papers = data.Papers?.Select(ResultPapers.Create).ToList(),
                Uploader = ResultUploader.Create(data.Uploader),
                TrackId = data.TrackId
            };
        }
    }
}