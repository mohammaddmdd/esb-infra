namespace Mediator.Dgt.Pod.CorePlatform.CancelBlockCredit.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott
            };
        }
    }
}