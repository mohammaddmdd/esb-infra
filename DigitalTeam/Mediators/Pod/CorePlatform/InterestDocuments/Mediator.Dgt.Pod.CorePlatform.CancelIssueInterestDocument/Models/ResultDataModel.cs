namespace Mediator.Dgt.Pod.CorePlatform.CancelIssueInterestDocument.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public long? Count { get; set; }

        public string Ott { get; set; }

        public bool? Result { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott,
                Result = response.Result
            };
        }
    }
}