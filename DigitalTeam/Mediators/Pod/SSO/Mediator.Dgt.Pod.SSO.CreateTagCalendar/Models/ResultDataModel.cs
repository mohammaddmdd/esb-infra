using Mediator.Dgt.Pod.SSO.CreateTagCalendar.Models.ResultModels;

namespace Mediator.Dgt.Pod.SSO.CreateTagCalendar.Models
{
    internal class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public ResultTagInformation Result { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                Count = response.Count,
                Ott = response.Ott,
                ReferenceNumber = response.ReferenceNumber,
                Result = ResultTagInformation.Create(response.Result)
            };
        }
    }
}
