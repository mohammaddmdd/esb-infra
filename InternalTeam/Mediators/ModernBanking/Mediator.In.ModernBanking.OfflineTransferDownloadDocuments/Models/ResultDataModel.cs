namespace Mediator.In.ModernBanking.OfflineTransferDownloadDocuments.Models
{
    public class ResultDataModel
    {
        public ResultData Result { get; set; }

        public static ResultDataModel Create(string fileName, string fileContent)
        {
            if (string.IsNullOrEmpty(fileName) && string.IsNullOrEmpty(fileContent))
            {
                return null;
            }

            return new ResultDataModel
            {
                Result = new ResultData
                {
                    FileName = fileName,
                    FileContent = fileContent
                }
            };
        }
    }

    public class ResultData
    {
        public string FileName { get; set; }
        public string FileContent { get; set; }
    }
}