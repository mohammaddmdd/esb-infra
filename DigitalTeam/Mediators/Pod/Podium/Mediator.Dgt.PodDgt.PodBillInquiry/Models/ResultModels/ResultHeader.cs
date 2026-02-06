using Mediator.Dgt.PodDgt.PodBillInquiry.Models.ResponseModels;

namespace Mediator.Dgt.PodDgt.PodBillInquiry.Models.ResultModels
{
    public class ResultHeader
    {
        public string KeepAlive { get; set; }

        public string ArPoweredBy { get; set; }

        public string ArAtime { get; set; }

        public string Server { get; set; }

        public string Connection { get; set; }

        public string Upgrade { get; set; }

        public string Date { get; set; }

        public string AcceptRanges { get; set; }

        public string ArRequestId { get; set; }

        public string CacheControl { get; set; }

        public long ArSid { get; set; }

        public string Vary { get; set; }

        public string Expires { get; set; }

        public string XXssProtection { get; set; }

        public string ContentType { get; set; }

        public static ResultHeader Create(ResponseHeader data)
        {
            if (data == null) return null;
            return new ResultHeader
            {

                KeepAlive = data.KeepAlive,
                ArPoweredBy = data.ArPoweredBy,
                ArAtime = data.ArAtime,
                Server = data.Server,
                Connection = data.Connection,
                Upgrade = data.Upgrade,
                Date = data.Date,
                AcceptRanges = data.AcceptRanges,
                ArRequestId = data.ArRequestId,
                CacheControl = data.CacheControl,
                ArSid = data.ArSid,
                Vary = data.Vary,
                Expires = data.Expires,
                XXssProtection = data.XXssProtection,
                ContentType = data.ContentType
            };



        }
    }
}
