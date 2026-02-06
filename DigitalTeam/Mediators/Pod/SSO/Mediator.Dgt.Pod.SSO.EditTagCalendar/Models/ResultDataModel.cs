using Mediator.Dgt.Pod.SSO.EditTagCalendar.Models.ResultModels;

namespace Mediator.Dgt.Pod.SSO.EditTagCalendar.Models
{
    internal class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public ResultCategoryTag Result { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                Count = response.Count,
                Ott = response.Ott,
                ReferenceNumber = response.ReferenceNumber,
                Result = ResultCategoryTag.Create(response.Result)
            };
        }
    }
}