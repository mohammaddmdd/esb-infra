using Mediator.Ex.Ftp.UploadFile.Interfaces;
using Newtonsoft.Json;

namespace Mediator.Ex.Ftp.UploadFile.Models
{
    public class InputRequest: IRequest
    {
        [JsonProperty(Required = Required.Always)]
        public string ConnectionName { get; set; }

        [JsonProperty(Required = Required.Always)]
        public string Host { get; set; }

        [JsonProperty(Required = Required.Always)]
        public string UserName { get; set; }

        [JsonProperty(Required = Required.Always)]
        public string Password { get; set; }

        [JsonProperty(Required = Required.Always)]
        public string Path { get; set; }

        [JsonProperty(Required = Required.Always)]
        public string FileName { get; set; }

        [JsonProperty(Required = Required.Always)]
        public string Content { get; set; }

        public bool? KeepAlive { get; set; }
        public int? ConnectionLimit { get; set; }
        public double? ReadWriteTimeout { get; set; }
    }
}
