namespace Mediator.Ex.Mana.CardModify.Models.SubModels
{
    public class ResultData
    {
        public string Trace { get; set; }

        public static ResultData Create(SuccessResponse response)
        {
            if (response?.Result == null) return null;
            return new ResultData
            {
                Trace = response.Result.Trace
            };
        }
    }
}
