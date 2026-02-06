namespace Mediator.Ex.IranianRanking.GetLastStatusOfBouncedCheque.Models.SubModels
{
    public class ResultData
    {
        public List<DataOutput> Data { get; set; }

        public static ResultData Create(Response response)
        {
            if (response?.Data == null)
                return null;

            return new ResultData
            {
                Data = response.Data != null && response.Data.Count > 0 ? response.Data.Select(DataOutput.Create).ToList() : null,
            };
        }
    }
}
