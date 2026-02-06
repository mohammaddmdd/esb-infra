namespace Test.Unit.Mediators.Cbi.Mana.CardModify.Models.SubModels
{
    public class ResultDataTest
    {
        public string Trace { get; set; }

        internal static ResultDataTest Create(SuccessResultResponseTest response)
        {
            if (response == null)
                return null;

            return new ResultDataTest
            {
                Trace = response.Trace
            };
        }
    }
}
