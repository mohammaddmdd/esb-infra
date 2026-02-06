namespace Mediator.Dgt.Pod.PodSpace.PodDownloadFile.Models.ResultModels
{
    public class ResultFileDetail
    {
        public string FileName { get; set; }

        public string File { get; set; }

        public static ResultFileDetail Create(PodDownloadFileDto fileInfo)
        {
            if (fileInfo == null)
                return null;

            return new ResultFileDetail()
            {
                FileName = fileInfo.FileName,
                File = fileInfo.File,
            };
        }
    }
}
