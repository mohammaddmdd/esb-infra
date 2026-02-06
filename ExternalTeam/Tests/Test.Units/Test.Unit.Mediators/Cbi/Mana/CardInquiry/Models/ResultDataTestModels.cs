namespace Test.Unit.Mediators.Cbi.Mana.CardInquiry.Models
{
    public class ResultDataTest
    {
        public string Trace { get; set; }

        public string State { get; set; }

        internal static ResultDataTest Set(SuccessResponseTest response)
        {
            if (response?.SuccesResult == null)
                return null;

            return new ResultDataTest
            {
                Trace = response.SuccesResult.Trace,
                State = response.SuccesResult.State
            };
        }
    }
}
