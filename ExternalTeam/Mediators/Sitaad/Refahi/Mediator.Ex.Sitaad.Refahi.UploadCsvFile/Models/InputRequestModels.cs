using MultipartContent = ServiceBus.ApiGateway.Core.Business.MessageQueue.MultipartContent;

namespace Mediator.Ex.Sitaad.Refahi.UploadCsvFile.Models
{
    public class InputRequest
    {
        public string Tbc { get; set; }

        public byte[] File { get; set; }

        public string FileName { get; set; }

        public static InputRequest Set(Dictionary<string, MultipartContent> MultipartContents)
        {
            var inputRequest = new InputRequest();

            if (MultipartContents.TryGetValue("file", out var file))
            {
                inputRequest.File = file.Content;
                inputRequest.FileName = file.FileName;
            }

            if (MultipartContents.TryGetValue("tbc", out var tbc))
                inputRequest.Tbc = tbc.ContentString;
            
            return inputRequest;
        }
    }
}
