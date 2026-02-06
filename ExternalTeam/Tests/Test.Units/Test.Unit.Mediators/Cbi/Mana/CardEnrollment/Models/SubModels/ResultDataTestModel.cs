
namespace Test.Unit.Mediators.Cbi.Mana.CardEnrollment.Models.SubModels
{
    public class ResultDataTest
    {
        public string Trace { get; set; }        

        internal static ResultDataTest Set(SuccessResponseTestModel response)
        {
            if (response?.Result.Trace == null)
                return null;

            return new ResultDataTest
            {
                Trace = response.Result.Trace               
            };
        }
    }
}
