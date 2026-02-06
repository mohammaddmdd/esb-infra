
using Newtonsoft.Json;
using Mediator.Ex.Email.Send.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using MultipartContent = ServiceBus.ApiGateway.Core.Business.MessageQueue.MultipartContent;

namespace Mediator.Ex.Email.Send.Models
{
    public class InputRequest
    {
        public string From { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<string> To { get; set; }

        [JsonProperty(Required = Required.Always)]
        public string Subject { get; set; }

        public string Body { get; set; }
        public List<string> Bcc { get; set; }
        public List<string> Cc { get; set; }
        public string ConnectionName { get; set; }
        public string SmtpHost { get; set; }
        public string Password { get; set; }
        public int? Port { get; set; }
        public double? ConnectionTimeOut { get; set; }
        public bool UseSsl { get; set; }

        public Dictionary<string, byte[]> Attachments { get; set; }

        public static InputRequest SetAndValidate(Dictionary<string, MultipartContent> MultipartContents, double totalSize)
        {
            var inputRequest = new InputRequest();
            var errorList = new List<ErrorItem>();

            MultipartContents.TryGetValue("from", out var _from);
            MultipartContents.TryGetValue("password", out var _password);
            MultipartContents.TryGetValue("to", out var _to);
            MultipartContents.TryGetValue("subject", out var _subject);
            MultipartContents.TryGetValue("body", out var _body);
            MultipartContents.TryGetValue("bcc", out var _bcc);
            MultipartContents.TryGetValue("cc", out var _cc);
            MultipartContents.TryGetValue("connectionname", out var _connectionname);
            MultipartContents.TryGetValue("smtphost", out var _smtphost);
            MultipartContents.TryGetValue("port", out var _port);
            MultipartContents.TryGetValue("connectiontimeout", out var _connectiontimeout);
            MultipartContents.TryGetValue("usessl", out var _usessl);


            if (!string.IsNullOrEmpty(_smtphost?.ContentString) && string.IsNullOrEmpty(_from?.ContentString))
                errorList.Add(CommonHelpers.GetErrorItem(3064, "from", null));
            else
                inputRequest.From = _from?.ContentString;

            if (!string.IsNullOrEmpty(_smtphost?.ContentString) && string.IsNullOrEmpty(_password?.ContentString))
                errorList.Add(CommonHelpers.GetErrorItem(3064, "password", null));
            else
                inputRequest.Password = _password?.ContentString;

            if (!string.IsNullOrEmpty(_to?.ContentString))
                inputRequest.To = _to.ContentString.SplitString(",").ToList();
            else
                errorList.Add(CommonHelpers.GetErrorItem(3064, "to", null));

            if (!string.IsNullOrEmpty(_subject?.ContentString))
                inputRequest.Subject = _subject?.ContentString;
            else
                errorList.Add(CommonHelpers.GetErrorItem(3064, "subject", null));

            inputRequest.Body = _body?.ContentString;

            if (!string.IsNullOrEmpty(_bcc?.ContentString))
                inputRequest.Bcc = _bcc?.ContentString?.SplitString(",").ToList();

            if (!string.IsNullOrEmpty(_cc?.ContentString))
                inputRequest.Cc = _cc?.ContentString?.SplitString(",").ToList();

            inputRequest.ConnectionName = _connectionname?.ContentString;
            inputRequest.SmtpHost = _smtphost?.ContentString;

            if (!string.IsNullOrEmpty(_port?.ContentString))
                inputRequest.Port = _port?.ContentString.ToSafeInt();

            if (!string.IsNullOrEmpty(_connectiontimeout?.ContentString))
                inputRequest.ConnectionTimeOut = _connectiontimeout?.ContentString.ToSafeLong();

            if (!string.IsNullOrEmpty(_usessl?.ContentString))
                inputRequest.UseSsl = _usessl.ContentString.ToSafeBool();

            var attachments = MultipartContents.Where(w => w.Key.StartsWith("attach")).Select(s => s.Value).ToList();
            if (attachments != null && attachments.Any())
            {
                foreach (var item in attachments)
                {
                    var size = item.Content.Length / 1048576d;
                    if (totalSize > size)
                    {
                        inputRequest.Attachments = attachments.ToDictionary(x => x.FileName, y => y.Content);
                        totalSize -= size;
                    }
                    else
                        errorList.Add(CommonHelpers.GetErrorItem(3064, "attachment", null));
                }
            }

            if (errorList.Any())
                throw new MediatorException("InvalidReq", 1038, errorList);

            return inputRequest;

        }
    }
}
