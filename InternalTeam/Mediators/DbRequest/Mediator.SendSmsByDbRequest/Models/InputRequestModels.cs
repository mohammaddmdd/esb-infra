using System.Text.RegularExpressions;

namespace Mediator.SendSmsByDbRequest.Models
{
    public class RequestModel
    {
        public string MessageBody { get; set; }

        public List<string> MobileNumbers { get; set; }

        public string TransactionNumber { get; set; }

        public string SmsType { get; set; }

        public string Scheduler { get; set; }

        public bool IsBadRequest()
        {
            return MobileNumbers == null || !MobileNumbers.Any() || MobileNumbers.Any(a => !new Regex(@"09[0-9]{9}").IsMatch(a)) || string.IsNullOrEmpty(MessageBody);
        }

        public static RequestModel Create(RequestModel request, string body)
        {
            var req = new RequestModel
            {
                MessageBody = body,
                MobileNumbers = new List<string>(),
                SmsType = request.SmsType
            };
            req.MobileNumbers.Add(request.MobileNumbers.First());
            return req;
        }

        public static RequestModel Create(RequestModel request)
        {
            var req = new RequestModel
            {
                MessageBody = request.MessageBody,
                MobileNumbers = new List<string>(),
                SmsType = request.SmsType
            };
            req.MobileNumbers.Add(request.MobileNumbers.First());
            return req;
        }
    }
}
