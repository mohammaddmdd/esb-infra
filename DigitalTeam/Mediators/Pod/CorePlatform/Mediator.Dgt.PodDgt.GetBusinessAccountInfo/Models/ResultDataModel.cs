using Mediator.Dgt.PodDgt.GetBusinessAccountInfo.Models.ResultModels;

namespace Mediator.Dgt.PodDgt.GetBusinessAccountInfo.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public ResultAccountInfo AccountInfo { get; set; }

        internal static ResultData Create(Response response)
        {
            if (response == null)
                return null;

            return new ResultData
            {
                Ott = response.Ott,
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                AccountInfo = ResultAccountInfo.Create(response.Result)
            };
        }
    }
}