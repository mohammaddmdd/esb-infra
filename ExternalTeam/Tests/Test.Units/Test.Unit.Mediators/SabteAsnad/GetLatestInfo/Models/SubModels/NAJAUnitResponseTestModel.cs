using Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Models.ResponseModels;

namespace Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Models.SubModels
{
    public class NAJAUnitResponseTest
    {        
        public string Code { get; set; }       
        public string State { get; set; }       
        public string UnitName { get; set; }

        public static NAJAUnitResponseTest Set(ResponseTest response)
        {
            if (response == null) return null;

            return new NAJAUnitResponseTest
            {
                Code = response.TheCCompany.TheNajaUnit.Code,
                State = response.TheCCompany.TheNajaUnit.State,
                UnitName = response.TheCCompany.TheNajaUnit.UnitName,
            };
        }
    }

    public class NAJAUnitResultTest
    {        
        public string Code { get; set; }        
        public string State { get; set; }        
        public string UnitName { get; set; }

        public static NAJAUnitResultTest Set(ResponseTest response)
        {
            if (response == null) return null;

            return new NAJAUnitResultTest
            {
                Code = response.TheCCompany.TheNajaUnit.Code,
                State = response.TheCCompany.TheNajaUnit.State,
                UnitName = response.TheCCompany.TheNajaUnit.UnitName,
            };
        }
    }
}
