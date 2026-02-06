namespace Mediator.Ex.Hovita.Barat.PublishRequestCancel.Models.SubModels
{
    public class ResultData
    {
        public bool? IsSuccessfullyInformed { get; set; }


        public static ResultData Create(Info response)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                IsSuccessfullyInformed = response.IsSuccessfullyInformed,
            };
        }
    }
}
