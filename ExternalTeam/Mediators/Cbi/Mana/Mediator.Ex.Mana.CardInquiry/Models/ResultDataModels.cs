namespace Mediator.Ex.Mana.CardInquiry.Models
{
    public class ResultData
    {
        public string Trace { get; set; }

        public string State { get; set; }

        internal static ResultData Set(SuccessResponse response)
        {
            if (response?.SuccesResult == null)
                return null;

            return new ResultData
            {
                Trace = response.SuccesResult.Trace.ToString(),
                State = response.SuccesResult.State
            };
        }
    }
}
