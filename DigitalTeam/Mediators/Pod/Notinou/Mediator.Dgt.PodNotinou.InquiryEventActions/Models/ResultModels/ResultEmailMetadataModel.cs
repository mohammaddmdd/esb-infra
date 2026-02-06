using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.InquiryEventActions.Models.ResponseModels
{
    public class ResultEmailMetadata
    {
        public string Subject { get; set; }

        public List<string> Cc { get; set; }

        public List<string> Bcc { get; set; }

        public List<string> FileHashes { get; set; }

        public static ResultEmailMetadata Create(ResponseEmailMetadata data)
        {
            if (data == null)
                return null;

            return new ResultEmailMetadata()
            {
                Subject = data.Subject,
                Cc = data.Cc,
                Bcc = data.Bcc,
                FileHashes = data.FileHashes
            };
        }
    }
}
