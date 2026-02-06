using Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Models.ResponseModels;

namespace Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Models.SubModels
{
    public class CICompanyTypeResponseTest
    {        
        public string Code { get; set; }      
        public string State { get; set; }        
        public string Title { get; set; }

        public static CICompanyTypeResponseTest Set(ResponseTest response)
        {
            if (response == null) return null;

            return new CICompanyTypeResponseTest
            {
                Code = response.TheCCompany.TheCICompanyType.Code,
                State = response.TheCCompany.TheCICompanyType.State,
                Title = response.TheCCompany.TheCICompanyType.Title
            };
        }
    }

    public class CICompanyTypeResultTest
    {        
        public string Code { get; set; }        
        public string State { get; set; }        
        public string Title { get; set; }

        public static CICompanyTypeResultTest Set(ResponseTest response)
        {
            if (response == null) return null;

            return new CICompanyTypeResultTest
            {
                Code = response.TheCCompany.TheCICompanyType.Code,
                State = response.TheCCompany.TheCICompanyType.State,
                Title = response.TheCCompany.TheCICompanyType.Title
            };
        }
    }
}
