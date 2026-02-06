namespace Mediator.Ex.Walex.Balance.Models.SubModels
{
    public class ResultData
    {
        public decimal? Credit { get; set; }

        public string Status { get; set; }

        public static ResultData Set(Response response)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                Credit = response.Credit,
                Status = response.Status
            };
        }
    }
}
