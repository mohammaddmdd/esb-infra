using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.MessageQueue
{
    public class MultipartContent
    {
        public string FileName { get; set; }
        public MediaTypeHeaderValue FileType { get; set; }
        public MultipartPropType PropType { get; set; }
        public byte[] Content { get; set; }
        public string ContentString => Encoding.UTF8.GetString(Content);
    }

    public enum MultipartPropType
    {
        Text,
        File
    }
}
