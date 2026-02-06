using Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Models.ResponseModels;

namespace Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Models.SubModels
{
    public class GeoLocationResponseTest
    {       
        public string State { get; set; }        
        public string LocationCode { get; set; }        
        public string LocationName { get; set; }        
        public string LocationType { get; set; }

        public static GeoLocationResponseTest Set(ResponseTest response)
        {
            if (response == null) return null;

            return new GeoLocationResponseTest
            {
                State = response.TheCCompany.TheGeoLocation.State,
                LocationCode = response.TheCCompany.TheGeoLocation.LocationCode,
                LocationName = response.TheCCompany.TheGeoLocation.LocationName,
                LocationType = response.TheCCompany.TheGeoLocation.LocationType
            };
        }
    }

    public class GeoLocationResultTest
    {        
        public string State { get; set; }        
        public string LocationCode { get; set; }        
        public string LocationName { get; set; }        
        public string LocationType { get; set; }

        public static GeoLocationResultTest Set(ResponseTest response)
        {
            if (response == null) return null;

            return new GeoLocationResultTest
            {
                State = response.TheCCompany.TheGeoLocation.State,
                LocationCode = response.TheCCompany.TheGeoLocation.LocationCode,
                LocationName = response.TheCCompany.TheGeoLocation.LocationName,
                LocationType = response.TheCCompany.TheGeoLocation.LocationType
            };
        }
    }
}
