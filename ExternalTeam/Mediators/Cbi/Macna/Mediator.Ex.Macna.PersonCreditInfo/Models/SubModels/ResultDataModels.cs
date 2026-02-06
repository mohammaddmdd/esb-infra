namespace Mediator.Ex.Macna.PersonCreditInfo.Models.SubModels
{
    public interface IResultData { }
    public class ResultData : IResultData
    {
        public long? Trace { get; set; }

        public long? TraceId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string NationalCode { get; set; }

        public RemainResult Remain { get; set; }

        public List<HistoryResult> HistoryList { get; set; }

        public static ResultData Create(SuccessResult response, long? traceId)
        {
            if (response is null) return null;

            return new ResultData
            {
                Trace = response.Trace,
                TraceId = traceId,
                FirstName = response.FirstName,
                LastName = response.LastName,
                NationalCode = response.NationalCode,
                Remain = RemainResult.Set(response.Remain),
                HistoryList = response.HistoryList != null && response.HistoryList.Any() ? response.HistoryList.Select(HistoryResult.Set).ToList() : null
            };
        }
    }

    public class UnSuccessResultData : IResultData
    {
        public long? TraceId { get; set; }

        public static UnSuccessResultData Create(long? traceId)
        {
            if (traceId is null) return null;

            return new UnSuccessResultData
            {
                TraceId = traceId
            };
        }
    }
}
