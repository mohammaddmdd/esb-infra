namespace Mediator.Ex.Dgt.Pod.Podium.GetLastConscriptStatus.Start.Models.SubModels
{
    public class ResponseResultData
    {
        public string BirthDate { get; set; }
    }

    public class ResultData
    {
        public string BirthDate { get; set; }

        public static ResultData Create(Response response)
        {
            if (response is null)
                return null;
            return new ResultData
            {
                BirthDate = response.ResultData?.BirthDate,
            };
        }
    }
}
