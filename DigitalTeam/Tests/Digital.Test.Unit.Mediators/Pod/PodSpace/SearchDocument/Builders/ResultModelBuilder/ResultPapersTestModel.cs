using Mediator.Dgt.Pod.PodSpace.SearchDocument.Models.ResponseModels;

namespace Digital.Test.Unit.Mediators.Pod.PodSpace.SearchDocument.Builders.ResultModelBuilder
{
    public class ResultPapersTest
    {
        public string FileHash { get; set; }

        public string Status { get; set; }

        public static ResultPapersTest Create(ResponsePapers data)
        {
            if (data == null)
                return null;

            return new ResultPapersTest()
            {
                FileHash = data.FileHash,
                Status = data.Status
            };
        }
    }
}
