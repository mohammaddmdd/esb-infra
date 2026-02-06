namespace Mediator.Dgt.Pod.Podium.NajaInsertVirtualVosoli.Models.ResultModels
{
    public class ResultData
    {
        public string ReferenceId { get; set; }
        public static ResultData Create(Response response)
        {
            if(response == null)
                return null;

            return new ResultData()
            {
                ReferenceId = response.ReferenceNumber
            };
        }
    }
}
