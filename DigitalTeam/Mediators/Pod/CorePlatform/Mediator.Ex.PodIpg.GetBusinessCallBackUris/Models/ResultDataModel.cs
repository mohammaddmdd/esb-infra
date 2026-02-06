using Mediator.Ex.PodIpg.GetBusinessCallBackUris.Models.ResultModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.PodIpg.GetBusinessCallBackUris.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public List<ResultCallBackUri> CallBackUris { get; set; }

        internal static ResultData Create(Response data)
        {
            if (data == null)
                return null;

            return new ResultData()
            {
                Ott = string.IsNullOrWhiteSpace(data.Ott) ? null : data.Ott,
                ReferenceNumber = string.IsNullOrWhiteSpace(data.ReferenceNumber) ? null : data.ReferenceNumber,
                Count = data.Count,
                CallBackUris = data.Result != null && data.Result.Any() ? data.Result.Select(ResultCallBackUri.Create).ToList() : null
            };
        }
    }
}
