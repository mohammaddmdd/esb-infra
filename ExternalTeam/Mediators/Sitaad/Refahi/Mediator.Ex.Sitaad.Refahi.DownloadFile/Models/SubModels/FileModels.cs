using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Refahi.DownloadFile.Models.SubModels
{
    public class FileResponse
    {
        [JsonProperty("fileName")]
        public string FileName { get; set; }

        [JsonProperty("fileMimeType")]
        public string FileMimeType { get; set; }

        [JsonProperty("fileSize")]
        public string FileSize { get; set; }

        [JsonProperty("checksum")]
        public string CheckSum { get; set; }

        [JsonProperty("fileContent")]
        public string FileContent { get; set; }
    }

    public class FileResult
    {
        public string FileName { get; set; }

        public string FileMimeType { get; set; }

        public string FileSize { get; set; }

        public string CheckSum { get; set; }

        public string FileContent { get; set; }

        public static FileResult Create(FileResponse file)
        {
            if (file is null)
                return null;
            return new FileResult
            {
                FileSize = file.FileSize,
                FileName = file.FileName,
                FileContent = file.FileContent,
                FileMimeType = file.FileMimeType,
                CheckSum = file.CheckSum,                
            };
        }
    }
}