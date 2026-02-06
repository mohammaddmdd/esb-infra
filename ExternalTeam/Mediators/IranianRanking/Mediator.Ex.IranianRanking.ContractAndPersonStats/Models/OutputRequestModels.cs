namespace Mediator.Ex.IranianRanking.ContractAndPersonStats.Models
{
    public class OutputRequest
    {
        public int Page { get; set; }

        public int PageSize { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null) return null;

            return new OutputRequest
            {
                Page = inputRequest.Page,
                PageSize = inputRequest.PageSize,
            };
        }
    }
}
