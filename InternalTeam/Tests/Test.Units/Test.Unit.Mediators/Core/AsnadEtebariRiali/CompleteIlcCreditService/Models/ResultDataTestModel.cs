namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.CompleteIlcCreditService.Models
{
    public class ResultDataTest
    {
        public string CreditNumber { get; set; }

        public static ResultDataTest Create(ResponseTest data)
        {
            if (data == null)
                return null;

            return new ResultDataTest()
            {
                CreditNumber = data.CompleteIlcCreditVO?.CreditNumber
            };
        }
    }
}