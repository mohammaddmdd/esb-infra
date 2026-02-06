using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Sitaad.Refahi.DownloadFile.Models.SubModels
{
    public class ResultData
    {
        public List<FileResult> Files { get; set; }

        public static ResultData Create(Data data)
        {
            if(data is null)
                return null;

            return new ResultData
            {
                Files = data.Files.AnyNotNull() ? data.Files.Select(FileResult.Create).ToList() : null
            };
        }
    }
}
