using Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Models.SubModels;

namespace Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Models
{
    public class OutputRequestTest
    {
        public string UserName { get; set; }

        public string PassWord { get; set; }

        public TheCCompanyOutputRequestTest TheCCompany { get; set; }

        internal static OutputRequestTest Create(InputRequestTest inputRequest, string userName, string password)
        {
            if (inputRequest == null) return null;

            return new OutputRequestTest()
            {
                UserName = userName,
                PassWord = password,
                TheCCompany = TheCCompanyOutputRequestTest.Set(inputRequest.NationalCode)
            };
        }        
    }
}
