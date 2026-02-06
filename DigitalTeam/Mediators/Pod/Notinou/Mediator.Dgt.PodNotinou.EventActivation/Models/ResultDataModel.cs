
namespace Mediator.Dgt.PodNotinou.EventActivation.Models
{
    public class ResultData
    {
        public bool? Result { get; set; }

        public long? TotalCount { get; set; }

        public decimal? Price { get; set; }

        public long? Status { get; set; }

        public static ResultData Create(Response response)
        {
            if(response == null)
                return null;

            return new ResultData
            {
                Result = response.Content,
                Price = response.Price,
                Status = response.Status,
                TotalCount = response.TotalCount
            };
        }
    }
}
