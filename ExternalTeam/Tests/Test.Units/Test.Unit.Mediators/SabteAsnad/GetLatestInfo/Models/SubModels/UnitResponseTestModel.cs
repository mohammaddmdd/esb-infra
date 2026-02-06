using Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Models.ResponseModels;

namespace Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Models.SubModels
{
    public class UnitResponseTest
    {        
        public string Code { get; set; }       
        public string State { get; set; }        
        public string UnitName { get; set; }

        public static UnitResponseTest Set(ResponseTest response)
        {
            if (response == null) return null;

            return new UnitResponseTest
            {
                Code = response.TheCCompany.TheUnit.Code,
                State = response.TheCCompany.TheUnit.State,
                UnitName = response.TheCCompany.TheUnit.UnitName,
            };
        }
    }

    public class UnitResultTest
    {       
        public string Code { get; set; }        
        public string State { get; set; }       
        public string UnitName { get; set; }

        public static UnitResultTest Set(ResponseTest response)
        {
            if (response == null) return null;

            return new UnitResultTest
            {
                Code = response.TheCCompany.TheUnit.Code,
                State = response.TheCCompany.TheUnit.State,
                UnitName = response.TheCCompany.TheUnit.UnitName,
            };
        }
    }
}
