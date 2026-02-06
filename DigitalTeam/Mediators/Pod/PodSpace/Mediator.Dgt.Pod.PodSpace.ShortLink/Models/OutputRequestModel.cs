using Mediator.Dgt.Pod.PodSpace.ShortLink.Helpers;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.PodSpace.ShortLink.Models
{
    public static class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest)
        {
            var urlEncodedParams = new List<KeyValuePair<string, string>>();
            urlEncodedParams.AddRange(new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>("urlOrContent", inputRequest.UrlOrContent),
                new KeyValuePair<string, string>("shortenObjectKind", inputRequest.ShortenObjectKind),

            });

            CommonHelper.CheckNotNull(urlEncodedParams, "hash", inputRequest.Hash);
            CommonHelper.CheckNotNull(urlEncodedParams, "expire", inputRequest.Expire);
            CommonHelper.CheckNotNull(urlEncodedParams, "tags", inputRequest.Tags);

            return urlEncodedParams;
        }
    }
}
