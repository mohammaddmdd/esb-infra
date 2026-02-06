
namespace Test.Unit.Mediators.IranianRanking.RegisterBasicReport.Models
{
    public class OutputRequestTest
    {
        public string NationalCode { get; set; }
        public string BranchCode { get; set; }
        public string Username { get; set; }
        public static OutputRequestTest Create(InputRequestTest inputRequest)
        {
            if (inputRequest is null)
                return null;
            return new OutputRequestTest
            {
                NationalCode = inputRequest.NationalCode,
                BranchCode = inputRequest.BranchCode,
                Username = inputRequest.UserName
            };
        }
    }
}
