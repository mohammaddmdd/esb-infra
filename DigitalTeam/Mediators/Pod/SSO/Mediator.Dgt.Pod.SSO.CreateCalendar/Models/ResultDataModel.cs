using Mediator.Dgt.Pod.SSO.CreateCalendar.Models.ResultModels;

namespace Mediator.Dgt.Pod.SSO.CreateCalendar.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public ResultCalendar Result { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                Count = response.Count,
                Ott = response.Ott,
                ReferenceNumber = response.ReferenceNumber,
                Result = ResultCalendar.Create(response.Result)
            };
        }
    }
}