using Mediator.Dgt.Pod.PodSpace.SearchDocument.Models.ResponseModels;

namespace Mediator.Dgt.Pod.PodSpace.SearchDocument.Models.ResultModels
{
    public class ResultPapers
    {
        public string FileHash { get; set; }

        public string Status { get; set; }

        public static ResultPapers Create(ResponsePapers data)
        {
            if (data == null)
                return null;

            return new ResultPapers()
            {
                FileHash = data.FileHash,
                Status = data.Status
            };
        }
    }
}
