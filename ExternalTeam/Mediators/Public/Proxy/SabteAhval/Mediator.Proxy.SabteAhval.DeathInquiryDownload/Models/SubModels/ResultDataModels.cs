using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Mediator.Proxy.SabteAhval.DeathInquiryDownload.Models.SubModels
{
    public class FailedResultData { }

    public class SuccessResultData
    {
        public string Data { get; set; }

        public string Filename { get; set; }

        public long Index { get; set; }

        public static SuccessResultData Create(ResponseData response)
        {
            if(response is null)
                return null;

            return new SuccessResultData
            {
                Data = response.Data,
                Filename = response.Filename,
                Index = response.Index,
            };
        }
    }
}
