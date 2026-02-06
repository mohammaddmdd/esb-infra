
namespace Test.Unit.Mediators.Core.Tashilat.ScoreUsage.Models
{
    public class ResultDataTest
    {
        public string TransactionCode { get; set; }

        public static ResultDataTest Create(ResponseTest data)
        {
            if (data == null)
                return null;

            return new ResultDataTest()
            {
                TransactionCode = data.TransactionCode
            };
        }
    }
}