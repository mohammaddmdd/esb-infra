using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Sitaad.Refahi.DownloadPrivateFile.Models.SubModels
{
    public class ResultData
    {
        public string FileId { get; set; }
        public string PrivateFile { get; set; }

        public static ResultData Create(Data data)
        {
            if(data is null)
                return null;

            return new ResultData
            {
                FileId = data.FileId,
                PrivateFile = data.PrivateFile,
            };
        }
    }
}
