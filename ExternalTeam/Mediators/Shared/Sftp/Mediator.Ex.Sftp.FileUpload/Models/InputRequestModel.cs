using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.Sftp.FileUpload.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using MultipartContent = ServiceBus.ApiGateway.Core.Business.MessageQueue.MultipartContent;

namespace Mediator.Ex.Sftp.FileUpload.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public string ConnectionName { get; set; }

        [JsonProperty(Required = Required.Always)]
        public string Host { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int Port { get; set; }

        [JsonProperty(Required = Required.Always)]
        public string UserName { get; set; }

        [JsonProperty(Required = Required.Always)]
        public string Password { get; set; }

        [JsonProperty(Required = Required.Always)]
        public string Path { get; set; }

        public string FileName { get; set; }

        public string Content { get; set; }

        public bool? KeepAlive { get; set; }

        public int? ConnectionLimit { get; set; }

        public double? ReadWriteTimeout { get; set; }

        public Dictionary<string, byte[]> Attachments { get; set; } = new Dictionary<string, byte[]>();

        public static InputRequest SetAndValidate(Dictionary<string, MultipartContent> MultipartContents, double totalSize)
        {
            var inputRequest = new InputRequest();
            var errorList = new List<ErrorItem>();

            MultipartContents.TryGetValue("connectionname", out var connectionname);
            MultipartContents.TryGetValue("host", out var host);
            MultipartContents.TryGetValue("port", out var port);
            MultipartContents.TryGetValue("username", out var username);
            MultipartContents.TryGetValue("password", out var password);
            MultipartContents.TryGetValue("path", out var path);
            MultipartContents.TryGetValue("filename", out var filename);
            MultipartContents.TryGetValue("content", out var content);
            MultipartContents.TryGetValue("keepalive", out var keepalive);
            MultipartContents.TryGetValue("connectionlimit", out var connectionlimit);
            MultipartContents.TryGetValue("readwritetimeout", out var readwritetimeout);

            if (!string.IsNullOrWhiteSpace(connectionname?.ContentString))
                inputRequest.ConnectionName = connectionname.ContentString;
            else
                errorList.Add(CommonHelper.GetErrorItem(3064, "ConnectionName", null));

            if (!string.IsNullOrWhiteSpace(host?.ContentString))
                inputRequest.Host = host.ContentString;
            else
                errorList.Add(CommonHelper.GetErrorItem(3064, "Host", null));

            if (!string.IsNullOrEmpty(port?.ContentString))
                inputRequest.Port = port.ContentString.ToSafeInt();
            else
                errorList.Add(CommonHelper.GetErrorItem(3064, "Port", null));

            if (!string.IsNullOrWhiteSpace(username?.ContentString))
                inputRequest.UserName = username.ContentString;
            else
                errorList.Add(CommonHelper.GetErrorItem(3064, "UserName", null));

            if (!string.IsNullOrWhiteSpace(password?.ContentString))
                inputRequest.Password = password.ContentString;
            else
                errorList.Add(CommonHelper.GetErrorItem(3064, "Password", null));

            if (!string.IsNullOrWhiteSpace(content?.ContentString) && !string.IsNullOrWhiteSpace(filename?.ContentString))
            {
                inputRequest.Content = content.ContentString;
                inputRequest.FileName = filename.ContentString;
            }
            else if (string.IsNullOrWhiteSpace(content?.ContentString) && !string.IsNullOrWhiteSpace(filename?.ContentString))
            {
                errorList.Add(CommonHelper.GetErrorItem(3064, "Content", null));
            }
            else if (!string.IsNullOrWhiteSpace(content?.ContentString) && string.IsNullOrWhiteSpace(filename?.ContentString))
            {
                errorList.Add(CommonHelper.GetErrorItem(3064, "FileName", null));
            }
            else
            {
                var attachments = MultipartContents.Where(w => w.Key.StartsWith("attach")).ToDictionary(ak => ak.Key, av => av.Value);

                if (attachments == null || !attachments.Any())
                    errorList.Add(CommonHelper.GetErrorItem(3064, "Attachments", null));
                else
                    foreach (var item in attachments)
                    {
                        var size = item.Value.Content.Length / 1048576d;
                        if (size < totalSize)
                        {
                            inputRequest.Attachments.Add(item.Value.FileName, item.Value.Content);
                            totalSize -= size;
                        }
                        else
                            errorList.Add(CommonHelper.GetErrorItem(1069, item.Key, null));
                    }
            }

            if (!string.IsNullOrWhiteSpace(path?.ContentString))
                inputRequest.Path = path.ContentString;

            if (!string.IsNullOrWhiteSpace(keepalive?.ContentString))
                inputRequest.KeepAlive = keepalive.ContentString.ToSafeBool();

            if (!string.IsNullOrWhiteSpace(connectionlimit?.ContentString))
                inputRequest.ConnectionLimit = connectionlimit.ContentString.ToSafeInt();

            if (!string.IsNullOrWhiteSpace(readwritetimeout?.ContentString))
                inputRequest.ReadWriteTimeout = readwritetimeout.ContentString.ToSafeLong();

            if (errorList.Any())
                throw new MediatorException("InvalidReq", 1038, errorList);

            return inputRequest;
        }
    }
}
