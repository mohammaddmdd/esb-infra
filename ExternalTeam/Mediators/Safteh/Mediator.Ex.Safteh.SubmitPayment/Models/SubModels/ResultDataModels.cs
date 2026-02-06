namespace Mediator.Ex.Safteh.SubmitPayment.Models.SubModels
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
