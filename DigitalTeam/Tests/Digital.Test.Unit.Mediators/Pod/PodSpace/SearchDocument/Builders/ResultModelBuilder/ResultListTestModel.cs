using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.PodSpace.SearchDocument.Shared;
using Mediator.Dgt.Pod.PodSpace.SearchDocument.Models.ResponseModels;
using System.Collections.Generic;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.PodSpace.SearchDocument.Builders.ResultModelBuilder
{
    public class ResultListTest
    {
        public string FormType { get; set; }

        public string FileHash { get; set; }

        public List<string> Attachments { get; set; }

        public ResultUploaderTest Uploader { get; set; }

        public string Status { get; set; }

        public string Created { get; set; }

        public string Updated { get; set; }

        public string Name { get; set; }

        public long? BranchId { get; set; }

        public string TrackId { get; set; }

        public ResultDetailsTest Details { get; set; }

        public List<ResultPapersTest> Papers { get; set; }

        public static ResultListTest Create(ResponseList data)
        {
            return new ResultListTest
            {
                Status = data.Status,
                Attachments = data.Attachments,
                BranchId = data.BranchId,
                Details = ResultDetailsTest.Create(data.Details),
                FileHash = data.FileHash,
                FormType = data.FormType,
                Name = data.Name,
                TrackId = data.TrackId,
                Updated = data.Updated.ConvertMillisecondToDateTimeString(ConstVariables.DateTimeFormatInMilliSeconds),
                Created = data.Created.ConvertMillisecondToDateTimeString(ConstVariables.DateTimeFormatInMilliSeconds),
                Papers = data.Papers?.Select(ResultPapersTest.Create)?.ToList(),
                Uploader = ResultUploaderTest.Create(data.Uploader)
            };
        }
    }
}