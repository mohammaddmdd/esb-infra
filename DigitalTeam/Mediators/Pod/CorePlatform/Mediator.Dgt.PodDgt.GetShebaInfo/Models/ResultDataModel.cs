using Mediator.Dgt.PodDgt.GetShebaInfo.Models.ResultModels;

namespace Mediator.Dgt.PodDgt.GetShebaInfo.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public ResultShebaInfo Result { get; set; }

        internal static ResultData Create( Response response) 
        {
            if (response == null)
                return null;
             return new ResultData
            {
                Ott = string.IsNullOrEmpty(response.Ott) ? null : response.Ott,
                ReferenceNumber = string.IsNullOrWhiteSpace(response.ReferenceNumber) ? null : response.ReferenceNumber,
                Count = response.Count,
                Result = ResultShebaInfo.Create(response),
            };
        }
    }
}
