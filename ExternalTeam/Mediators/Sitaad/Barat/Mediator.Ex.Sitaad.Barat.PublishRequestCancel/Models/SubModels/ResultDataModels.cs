namespace Mediator.Ex.Sitaad.Barat.PublishRequestCancel.Models.SubModels
{
    public class ResultData
    {
        public bool? IsSuccessfullyInformed { get; set; }

        public string ResponseMessage { get; set; }

        public static ResultData Create(Data response)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                IsSuccessfullyInformed = response.Info?.IsSuccessfullyInformed,
                ResponseMessage = response.ResMessage
            };
        }
    }
}
