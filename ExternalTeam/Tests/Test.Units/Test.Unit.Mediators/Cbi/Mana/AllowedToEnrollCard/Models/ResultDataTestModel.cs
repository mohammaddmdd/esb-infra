namespace Test.Unit.Mediators.Cbi.Mana.AllowedToEnrollCard.Models
{
    public class ResultDataTest
    {
        public string Trace { get; set; }
        public int? AllowedResult { get; set; }

        internal static ResultDataTest Set(SuccessedResponseTest response)
        {
            if (response?.SuccessResult == null)
                return null;

            return new ResultDataTest
            {
                Trace = response.SuccessResult.Trace,
                AllowedResult = response.SuccessResult.AllowedResult
            };
        }
    }
}
