namespace Mediator.Ex.Safteh.Delete.Models.SubModels
{
    public class ResultData
    {
        public string State { get; set; }

        public static ResultData Create(Response response)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                State = response.State
            };
        }
    }
}